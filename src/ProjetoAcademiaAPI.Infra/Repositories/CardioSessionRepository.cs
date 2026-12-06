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
    public class CardioSessionRepository : Repository<CardioSession>, ICardioSessionRepository
    {
        public CardioSessionRepository(AppDbContext context) : base(context)
        {
        }

        /// <summary>
        /// Lista paginada das sessões de cardio, da mais recente para a mais antiga (início, desempatado pelo Id).
        /// </summary>
        /// <param name="paging">Página e tamanho da página.</param>
        /// <param name="ct">O token usado para cancelar a operação assíncrona.</param>
        /// <returns>A página solicitada, sem rastreamento.</returns>
        public async Task<PagedResponse<CardioSession>> ListAsync(PaginationParameters paging, CancellationToken ct)
        {
            return await _context.Set<CardioSession>()
                .AsNoTracking()
                .OrderByDescending(x => x.StartedAt)
                .ThenByDescending(x => x.Id)
                .ToPagedResponseAsync(paging, ct);
        }

        /// <summary>
        /// Retorna as sessões de cardio que começaram entre as datas e horas especificadas, inclusive.
        /// </summary>
        /// <param name="start">O início do período.</param>
        /// <param name="end">O fim do período.</param>
        /// <param name="ct">O token usado para cancelar a operação assíncrona.</param>
        public async Task<IEnumerable<CardioSession>> GetByPeriodAsync(DateTimeOffset start, DateTimeOffset end, CancellationToken ct)
        {
            return await _context.Set<CardioSession>()
                .AsNoTracking()
                .Where(s => s.StartedAt >= start && s.StartedAt < end)
                .ToListAsync(ct);
        }


        /// <summary>
        /// Busca a sessão pelo ClientId gerado no app, com as séries. Usado na idempotência:
        /// um reenvio devolve o que já foi gravado.
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        public async Task<CardioSession?> GetByClientIdAsync(Guid clientId, CancellationToken ct)
        {
            return await _context.Set<CardioSession>().AsNoTracking()
                .FirstOrDefaultAsync(s => s.ClientId == clientId, ct);
        }
    }
}
