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
    public class WeightEntryRepository : Repository<WeightEntry>, IWeightEntryRepository
    {
        public WeightEntryRepository(AppDbContext context) : base(context)
        {
        }

        /// <summary>
        /// Lista paginada dos registros de peso, do mais recente para o mais antigo (data do registro, desempatada pelo Id).
        /// </summary>
        /// <param name="paging">Página e tamanho da página.</param>
        /// <param name="ct">O token usado para cancelar a operação assíncrona.</param>
        /// <returns>A página solicitada, sem rastreamento.</returns>
        public async Task<PagedResponse<WeightEntry>> ListAsync(PaginationParameters paging, CancellationToken ct)
        {
            return await _context.Set<WeightEntry>()
                .AsNoTracking()
                .OrderByDescending(x => x.EntryDate)
                .ThenByDescending(x => x.Id)
                .ToPagedResponseAsync(paging, ct);
        }

        /// <summary>
        /// Retorna o registro de peso mais recente, ou null se não houver registros.
        /// </summary>
        /// <param name="ct">O Token usado para cancelar a operação assíncrona.</param>
        public async Task<WeightEntry?> GetLastWeightEntryAsync(CancellationToken ct)
        {
            return await _context.Set<WeightEntry>()
                .AsNoTracking()
                .OrderByDescending(x => x.EntryDate)
                .ThenByDescending(x => x.Id)
                .FirstOrDefaultAsync(ct);

        }
    }
}
