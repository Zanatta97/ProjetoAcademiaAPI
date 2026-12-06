using ProjetoAcademiaAPI.Application.Common;
using ProjetoAcademiaAPI.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Interfaces.Repositories
{
    public interface ICardioSessionRepository : IRepository<CardioSession>
    {
        /// <summary>
        /// Lista paginada das sessões de cardio, da mais recente para a mais antiga, sem rastreamento.
        /// </summary>
        /// <param name="paging">Página e tamanho da página.</param>
        /// <param name="ct">Token de cancelamento</param>
        public Task<PagedResponse<CardioSession>> ListAsync(PaginationParameters paging, CancellationToken ct);

        /// <summary>
        /// Retorna as sessões de cardio que começaram entre as datas e horas especificadas, inclusive.
        /// </summary>
        /// <param name="start">O início do período.</param>
        /// <param name="end">O fim do período.</param>
        /// <param name="ct">O token usado para cancelar a operação assíncrona.</param>
        Task<IEnumerable<CardioSession>> GetByPeriodAsync(DateTimeOffset start, DateTimeOffset end, CancellationToken ct);


        /// <summary>
        /// Busca a sessão pelo ClientId gerado no app, com as séries. Usado na idempotência:
        /// um reenvio devolve o que já foi gravado.
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        public Task<CardioSession?> GetByClientIdAsync(Guid clientId, CancellationToken ct);
    }
}
