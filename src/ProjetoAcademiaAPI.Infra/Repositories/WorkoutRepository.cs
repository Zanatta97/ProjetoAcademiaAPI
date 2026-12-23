using Microsoft.EntityFrameworkCore;
using ProjetoAcademiaAPI.Application.Interfaces.Repositories;
using ProjetoAcademiaAPI.Domain.Entities;
using ProjetoAcademiaAPI.Infra.Context;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Infra.Repositories
{
    public class WorkoutRepository : Repository<Workout>, IWorkoutRepository
    {
        public WorkoutRepository(AppDbContext context) : base(context)
        {
        }

        /// <summary>
        /// Retorna uma consulta IQueryable de treinos com seus exercícios e séries planejadas.
        /// </summary>
        /// <returns>Um objeto IQueryable de treinos com seus exercícios e séries planejadas.</returns>
        private IQueryable<Workout> WithChildren()
        {
            return _context.Set<Workout>()
                .Include(w => w.Exercises)
                    .ThenInclude(e => e.Exercise)      // para o ExerciseName da response
                .Include(w => w.Exercises)
                    .ThenInclude(e => e.PlannedSets);   // para as séries
        }

        /// <summary>
        /// Retorna o treino com o identificador especificado, incluindo seus exercícios e séries planejadas.
        /// </summary>
        /// <param name="id">O ID do treino a ser recuperado.</param>
        /// <param name="ct">O Token usado para cancelar a operação assíncrona.</param>
        /// <returns>O treino com o identificador especificado, ou <c>null</c> se nenhum treino correspondente for encontrado.</returns>
        public override async Task<Workout?> GetByIdAsync(long id, CancellationToken ct)
        {
            return await WithChildren().FirstOrDefaultAsync(w => w.Id == id, ct);
        }

        /// <summary>
        /// Retorna o treino com o identificador especificado, incluindo seus exercícios e séries planejadas somente para leitura (sem rastreamento de alterações).
        /// </summary>
        /// <param name="id">O ID do treino a ser recuperado.</param>
        /// <param name="ct">O Token usado para cancelar a operação assíncrona.</param>
        /// <returns>O treino com o identificador especificado, ou <c>null</c> se nenhum treino correspondente for encontrado.</returns>
        public override async Task<Workout?> GetByIdReadOnlyAsync(long id, CancellationToken ct)
        {
            return await WithChildren().AsNoTracking().FirstOrDefaultAsync(w => w.Id == id, ct);
        }

        /// <summary>
        /// Verifica se o treino existe para o usuário atual, ativo ou arquivado, sem carregá-lo.
        /// </summary>
        /// <param name="id">O ID do treino a ser verificado.</param>
        /// <param name="ct">O Token usado para cancelar a operação assíncrona.</param>
        /// <returns>Verdadeiro se o treino existir para o usuário atual; caso contrário, falso.</returns>
        public async Task<bool> ExistsAsync(long id, CancellationToken ct)
        {
            return await _context.Set<Workout>().AnyAsync(w => w.Id == id, ct);
        }

        /// <summary>
        /// Retorna uma lista de treinos ativos (não arquivados) do banco de dados, ordenada por nome e desempatada pelo Id.
        /// </summary>
        /// <param name="ct">O Token usado para cancelar a operação assíncrona.</param>
        /// <returns>Uma lista de treinos ativos (não arquivados) do banco de dados. Sem os filhos pois é só a capa mesmo</returns>
        public async Task<IReadOnlyList<Workout>> ListAsync(CancellationToken ct)
        {
            return await _context.Set<Workout>()
                .AsNoTracking()
                .Where(w => !w.IsArchived)
                .OrderBy(w => w.Name)
                .ThenBy(w => w.Id)
                .ToListAsync(ct);
        }

        /// <summary>
        /// Retorna uma lista de todos os treinos, ativos e arquivados, ordenada por nome e desempatada pelo Id.
        /// </summary>
        /// <param name="ct">O Token usado para cancelar a operação assíncrona.</param>
        /// <returns>Uma lista de todos os treinos do banco de dados. Sem os filhos pois é só a capa mesmo</returns>
        public async Task<IReadOnlyList<Workout>> ListIncludingArchivedAsync(CancellationToken ct)
        {
            return await _context.Set<Workout>()
                .AsNoTracking()
                .OrderBy(w => w.Name)
                .ThenBy(w => w.Id)
                .ToListAsync(ct);
        }

        /// <summary>
        /// Retorna uma lista de treinos ativos (não arquivados) do banco de dados,
        /// incluindo seus exercícios e séries planejadas,
        /// ordenada por nome e desempatada pelo Id.
        /// </summary>
        /// <param name="ct">O token usado para cancelar a operação assíncrona.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains a read-only list of workouts.</returns>
        public async Task <IReadOnlyList<Workout>> ListWithChildrenAsync(CancellationToken ct)
        {
            return await WithChildren()
                .AsNoTracking()
                .Where(w => !w.IsArchived)
                .OrderBy(w => w.Name)
                .ThenBy(w => w.Id)
                .ToListAsync(ct);
        }
    }
}
