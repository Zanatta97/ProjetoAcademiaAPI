using ProjetoAcademiaAPI.Application.Common;
using ProjetoAcademiaAPI.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Interfaces.Repositories
{
    public interface IApiLogRepository : IRepository<ApiLog>
    {
        public void AddRange(IEnumerable<ApiLog> logs);
        public Task<int> DeleteOlderThanAsync(DateTimeOffset cutoff, CancellationToken ct);

        /// <summary>
        /// Lista paginada dos logs, do mais recente para o mais antigo, sem rastreamento.
        /// </summary>
        /// <param name="from">Início do período, inclusivo. Nulo não filtra.</param>
        /// <param name="to">Fim do período, exclusivo. Nulo não filtra.</param>
        /// <param name="userId">Usuário que fez a requisição. Nulo ou vazio não filtra.</param>
        /// <param name="path">Prefixo do caminho da requisição. Nulo ou vazio não filtra.</param>
        /// <param name="statusCode">Código de status HTTP exato. Nulo não filtra.</param>
        /// <param name="onlyErrors">Se verdadeiro, traz só as requisições com erro.</param>
        /// <param name="paging">Página e tamanho da página.</param>
        /// <param name="ct">Token de cancelamento</param>
        public Task<PagedResponse<ApiLog>> ListAsync(DateTimeOffset? from, DateTimeOffset? to, string? userId, string? path,
                                                     int? statusCode, bool onlyErrors, PaginationParameters paging, CancellationToken ct);

    }
}
