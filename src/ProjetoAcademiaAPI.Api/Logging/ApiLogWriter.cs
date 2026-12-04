using Microsoft.Extensions.Options;
using ProjetoAcademiaAPI.Application.Interfaces.Repositories;
using ProjetoAcademiaAPI.Domain.Entities;

namespace ProjetoAcademiaAPI.Api.Logging
{
    internal sealed class ApiLogWriter(
    ApiLogQueue queue,
    IServiceScopeFactory scopeFactory,
    IOptions<ApiLoggingOptions> options,
    ILogger<ApiLogWriter> logger) : BackgroundService
    {
        private const int BatchSize = 100;
        private static readonly TimeSpan CleanupInterval = TimeSpan.FromHours(24);

        // Valor mínimo: o primeiro flush depois da subida já faz a limpeza. Assim, reinícios frequentes
        // do App Service não adiam a retenção para sempre.
        private DateTimeOffset _lastCleanup = DateTimeOffset.MinValue;

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var batch = new List<ApiLog>(BatchSize);

            try
            {
                while (await queue.Reader.WaitToReadAsync(stoppingToken))
                {
                    batch.Clear();

                    while (batch.Count < BatchSize && queue.Reader.TryRead(out var log))
                        batch.Add(log);

                    await FlushAsync(batch, stoppingToken);
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                // Encerramento normal. O que ainda estava na fila se perde.
            }
        }

        private async Task FlushAsync(List<ApiLog> batch, CancellationToken ct)
        {
            try
            {
                // Escopo próprio: o worker é singleton e o DbContext é scoped. E o escopo é limpo:
                // se o erro registrado veio do banco, o DbContext da requisição pode estar inválido.
                using var scope = scopeFactory.CreateScope();
                var logs = scope.ServiceProvider.GetRequiredService<IApiLogRepository>();
                var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

                logs.AddRange(batch);
                await unitOfWork.SaveChangesAsync(ct);

                // A limpeza pega carona no flush, sem timer próprio. Um timer acordaria o banco
                // pausado todo dia, mesmo sem ninguém usando o app.
                if (DateTimeOffset.UtcNow - _lastCleanup >= CleanupInterval)
                {
                    var cutoff = DateTimeOffset.UtcNow.AddDays(-options.Value.RetentionDays);
                    await logs.DeleteOlderThanAsync(cutoff, ct);
                    _lastCleanup = DateTimeOffset.UtcNow;
                }
            }
            catch (Exception ex) when (!ct.IsCancellationRequested)
            {
                // Falha no log não pode derrubar a API: exceção que escapa de um BackgroundService
                // encerra a aplicação. Perde o lote e segue.
                logger.LogError(ex, "Falha ao gravar {Count} registros de log em banco", batch.Count);
            }
        }
    }
}