using Microsoft.EntityFrameworkCore;
using ProjetoAcademiaAPI.Application.Common;
using ProjetoAcademiaAPI.Application.Interfaces.Repositories;
using ProjetoAcademiaAPI.Domain.Entities;
using ProjetoAcademiaAPI.Infra.Context;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Infra.Repositories
{
    public class ApiLogRepository : Repository<ApiLog>, IApiLogRepository
    {
        public ApiLogRepository(AppDbContext context) : base(context)
        {
        }

        public void AddRange(IEnumerable<ApiLog> logs)
        {
            _context.Set<ApiLog>().AddRange(logs);
        }

        /// <summary>
        /// Deleta todos os registros de log que ocorreram antes do tempo de corte fornecido de forma assíncrona.
        /// </summary>
        /// <param name="cutoff">O tempo de corte. Logs que ocorreram antes deste tempo são excluídos.</param>
        /// <param name="ct">O token usado para cancelar a operação de salvamento assíncrona.</param>
        /// <returns>Retorna o número de registros excluídos.</returns>
        public Task<int> DeleteOlderThanAsync(DateTimeOffset cutoff, CancellationToken ct)
        {
            return _context.Set<ApiLog>().Where(l => l.OccurredAt < cutoff).ExecuteDeleteAsync(ct);
        }

        /// <summary>
        /// Lista paginada dos logs, ordenada do mais recente para o mais antigo e desempatada pelo Id.
        /// </summary>
        /// <remarks>
        /// ApiLog não tem filtro global de usuário: o log é consultado só por administradores e
        /// precisa enxergar as requisições de todos.
        /// </remarks>
        /// <param name="from">Início do período, inclusivo. Nulo não filtra.</param>
        /// <param name="to">Fim do período, exclusivo. Nulo não filtra.</param>
        /// <param name="userId">Usuário que fez a requisição. Nulo, vazio ou só espaços não filtra.</param>
        /// <param name="path">Prefixo do caminho da requisição. Nulo, vazio ou só espaços não filtra.</param>
        /// <param name="statusCode">Código de status HTTP exato. Nulo não filtra.</param>
        /// <param name="onlyErrors">Se verdadeiro, traz só as requisições com erro.</param>
        /// <param name="paging">Página e tamanho da página.</param>
        /// <param name="ct">O token de cancelamento a ser monitorado.</param>
        /// <returns>A página de logs que atendem aos filtros.</returns>
        public async Task<PagedResponse<ApiLog>> ListAsync(DateTimeOffset? from, DateTimeOffset? to, string? userId, string? path,
                                                           int? statusCode, bool onlyErrors, PaginationParameters paging, CancellationToken ct)
        {
            var query = _context.Set<ApiLog>().AsNoTracking();

            // Período semiaberto [from, to): o fim exclusivo evita contar duas vezes o registro
            // que cai exatamente na borda entre dois períodos consecutivos.
            if (from is not null)
            {
                query = query.Where(l => l.OccurredAt >= from);
            }

            if (to is not null)
            {
                query = query.Where(l => l.OccurredAt < to);
            }

            if (!string.IsNullOrWhiteSpace(userId))
            {
                var user = userId.Trim();
                query = query.Where(l => l.UserId == user);
            }

            // Prefixo (StartsWith vira LIKE 'x%'), para buscar uma rota e as sub-rotas dela.
            if (!string.IsNullOrWhiteSpace(path))
            {
                var prefix = path.Trim();
                query = query.Where(l => l.Path.StartsWith(prefix));
            }

            if (statusCode is not null)
            {
                query = query.Where(l => l.StatusCode == statusCode);
            }

            if (onlyErrors)
            {
                query = query.Where(l => l.IsError);
            }

            return await query
                .OrderByDescending(l => l.OccurredAt)
                .ThenByDescending(l => l.Id)
                .ToPagedResponseAsync(paging, ct);
        }
    }
}
