using ProjetoAcademiaAPI.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Interfaces.Repositories
{
    public interface IWorkoutRepository : IRepository<Workout>
    {
        /// <summary>
        /// Verifica se o treino existe para o usuário atual, ativo ou arquivado, sem carregá-lo.
        /// </summary>
        /// <param name="id">O ID do treino a ser verificado.</param>
        /// <param name="ct">Token de cancelamento</param>
        public Task<bool> ExistsAsync(long id, CancellationToken ct);

        /// <summary>
        /// Retorna apenas os treinos ativos (não arquivados), ordenados por nome, sem rastreamento.
        /// </summary>
        /// <param name="ct">Token de cancelamento</param>
        public Task<IReadOnlyList<Workout>> ListAsync(CancellationToken ct);

        /// <summary>
        /// Retorna todos os treinos, ativos e arquivados, ordenados por nome, sem rastreamento.
        /// </summary>
        /// <param name="ct">Token de cancelamento</param>
        public Task<IReadOnlyList<Workout>> ListIncludingArchivedAsync(CancellationToken ct);

        /// <summary>
        /// Retorna uma lista de treinos ativos (não arquivados) do banco de dados,
        /// incluindo seus exercícios e séries planejadas,
        /// ordenada por nome e desempatada pelo Id.
        /// </summary>
        /// <param name="ct">O token usado para cancelar a operação assíncrona.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains a read-only list of workouts.</returns>
        public Task<IReadOnlyList<Workout>> ListWithChildrenAsync(CancellationToken ct);
    }
}
