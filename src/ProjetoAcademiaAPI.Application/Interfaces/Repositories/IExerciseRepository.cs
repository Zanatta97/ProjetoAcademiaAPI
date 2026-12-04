using ProjetoAcademiaAPI.Application.Common;
using ProjetoAcademiaAPI.Domain.Entities;
using ProjetoAcademiaAPI.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Interfaces.Repositories
{
    public interface IExerciseRepository : IRepository<Exercise>
    {
        /// <summary>
        /// Valida os Ids retornados do client na sessão.
        /// </summary>
        /// <param name="exerciseIds">Ids dos exercícios realizados</param>
        /// <param name="ct">Token de cancelamento</param>
        public Task<bool> AllExistsAsync(IEnumerable<long> exerciseIds, CancellationToken ct);

        /// <summary>
        /// Lista paginada dos exercícios ativos (não arquivados), ordenada por nome, sem rastreamento.
        /// </summary>
        /// <param name="search">Trecho do nome a buscar. Nulo ou vazio não filtra.</param>
        /// <param name="muscleGroup">Grupo muscular a filtrar. Nulo não filtra.</param>
        /// <param name="paging">Página e tamanho da página.</param>
        /// <param name="ct">Token de cancelamento</param>
        public Task<PagedResponse<Exercise>> ListAsync(string? search, MuscleGroup? muscleGroup, PaginationParameters paging, CancellationToken ct);

        /// <summary>
        /// Lista paginada de todos os exercícios, ativos e arquivados, ordenada por nome, sem rastreamento.
        /// </summary>
        /// <param name="search">Trecho do nome a buscar. Nulo ou vazio não filtra.</param>
        /// <param name="muscleGroup">Grupo muscular a filtrar. Nulo não filtra.</param>
        /// <param name="paging">Página e tamanho da página.</param>
        /// <param name="ct">Token de cancelamento</param>
        public Task<PagedResponse<Exercise>> ListIncludingArchivedAsync(string? search, MuscleGroup? muscleGroup, PaginationParameters paging, CancellationToken ct);


        /// <summary>
        /// Retorna os exercícios com os Ids informados, sem paginação, ordenados por nome e desempatados pelo Id.
        /// </summary>
        public Task<IReadOnlyList<Exercise>> ListByIdsAsync(
            IEnumerable<long> exerciseIds, bool includeArchived, CancellationToken ct);
    }
}
