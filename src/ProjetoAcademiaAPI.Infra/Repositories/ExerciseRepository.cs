using Microsoft.EntityFrameworkCore;
using ProjetoAcademiaAPI.Application.Common;
using ProjetoAcademiaAPI.Application.Interfaces.Repositories;
using ProjetoAcademiaAPI.Domain.Entities;
using ProjetoAcademiaAPI.Domain.Enums;
using ProjetoAcademiaAPI.Infra.Context;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Infra.Repositories
{
    public class ExerciseRepository : Repository<Exercise>, IExerciseRepository
    {
        public ExerciseRepository(AppDbContext context) : base(context)
        {
        }

        /// <summary>
        /// Determina se todos os exercícios especificados existem no banco de dados.
        /// </summary>
        /// <param name="exerciseIds">Uma lista de IDs de exercícios a serem verificados.</param>
        /// <param name="ct">O token de cancelamento a ser monitorado.</param>
        /// <returns>Verdadeiro se todos os exercícios existirem; caso contrário, falso.</returns>
        /// <exception cref="ArgumentNullException">Lançada quando `exerciseIds` é `null`.</exception>
        public async Task<bool> AllExistsAsync(IEnumerable<long> exerciseIds, CancellationToken ct)
        {
            var ids = exerciseIds.Distinct().ToList();

            if (ids.Count == 0)
            {
                return true;
            }

            var found = await _context.Set<Exercise>().CountAsync(e => ids.Contains(e.Id), ct);
            return found == ids.Count;
        }

        /// <summary>
        /// Lista paginada dos exercícios ativos (não arquivados), ordenada por nome e desempatada pelo Id.
        /// </summary>
        /// <param name="search">Trecho do nome a buscar. Nulo, vazio ou só espaços não filtra.</param>
        /// <param name="muscleGroup">Grupo muscular a filtrar. Nulo não filtra.</param>
        /// <param name="paging">Página e tamanho da página.</param>
        /// <param name="ct">O token de cancelamento a ser monitorado.</param>
        /// <returns>A página de exercícios ativos que atendem aos filtros.</returns>
        public async Task<PagedResponse<Exercise>> ListAsync(string? search, MuscleGroup? muscleGroup, PaginationParameters paging, CancellationToken ct)
        {
            return await FilteredQuery(search, muscleGroup)
                .Where(e => !e.IsArchived)
                .OrderBy(e => e.Name)
                .ThenBy(e => e.Id)
                .ToPagedResponseAsync(paging, ct);
        }

        /// <summary>
        /// Lista paginada de todos os exercícios, ativos e arquivados, ordenada por nome e desempatada pelo Id.
        /// </summary>
        /// <param name="search">Trecho do nome a buscar. Nulo, vazio ou só espaços não filtra.</param>
        /// <param name="muscleGroup">Grupo muscular a filtrar. Nulo não filtra.</param>
        /// <param name="paging">Página e tamanho da página.</param>
        /// <param name="ct">O token de cancelamento a ser monitorado.</param>
        /// <returns>A página de exercícios que atendem aos filtros, arquivados inclusos.</returns>
        public async Task<PagedResponse<Exercise>> ListIncludingArchivedAsync(string? search, MuscleGroup? muscleGroup, PaginationParameters paging, CancellationToken ct)
        {
            return await FilteredQuery(search, muscleGroup)
                .OrderBy(e => e.Name)
                .ThenBy(e => e.Id)
                .ToPagedResponseAsync(paging, ct);
        }

        /// <summary>
        /// Monta a consulta sem rastreamento com os filtros opcionais de nome e grupo muscular.
        /// </summary>
        /// <remarks>
        /// O Name não recebe Trim nem ToLower: a collation da coluna (Latin1_General_CI_AI) já ignora
        /// caixa e acento. Só o termo de busca é aparado.
        /// </remarks>
        /// <param name="search">Trecho do nome a buscar. Nulo, vazio ou só espaços não filtra.</param>
        /// <param name="muscleGroup">Grupo muscular a filtrar. Nulo não filtra.</param>
        /// <returns>A consulta filtrada, ainda sem ordenação.</returns>
        private IQueryable<Exercise> FilteredQuery(string? search, MuscleGroup? muscleGroup)
        {
            var query = _context.Set<Exercise>().AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(e => e.Name.Contains(term));
            }

            if (muscleGroup is not null)
            {
                query = query.Where(e => e.MuscleGroup == muscleGroup);
            }

            return query;
        }


        /// <summary>
        /// Retorna os exercícios com os Ids informados, sem paginação, ordenados por nome e desempatados pelo Id.
        /// </summary>
        public async Task<IReadOnlyList<Exercise>> ListByIdsAsync(
            IEnumerable<long> exerciseIds, bool includeArchived, CancellationToken ct)
        {
            var ids = exerciseIds.Distinct().ToList();

            if (ids.Count == 0)
                return [];

            var query = _context.Set<Exercise>()
                .AsNoTracking()
                .Where(e => ids.Contains(e.Id));

            if (!includeArchived)
                query = query.Where(e => !e.IsArchived);

            return await query
                .OrderBy(e => e.Name)
                .ThenBy(e => e.Id)
                .ToListAsync(ct);
        }
    }
}
