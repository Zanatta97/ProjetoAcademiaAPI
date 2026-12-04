using ProjetoAcademiaAPI.Application.Common;
using ProjetoAcademiaAPI.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Interfaces.Repositories
{
    public interface IWeightEntryRepository : IRepository<WeightEntry>
    {
        /// <summary>
        /// Lista paginada dos registros de peso, do mais recente para o mais antigo, sem rastreamento.
        /// </summary>
        /// <param name="paging">Página e tamanho da página.</param>
        /// <param name="ct">Token de cancelamento</param>
        public Task<PagedResponse<WeightEntry>> ListAsync(PaginationParameters paging, CancellationToken ct);


        /// <summary>
        /// Retorna o registro de peso mais recente, ou null se não houver registros.
        /// </summary>
        /// <param name="ct">O Token usado para cancelar a operação assíncrona.</param>
        public Task<WeightEntry?> GetLastWeightEntryAsync(CancellationToken ct);
    }
}
