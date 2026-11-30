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
        /// Retorna o treino com o identificador especificado, incluindo seus exercícios e séries planejadas.
        /// </summary>
        /// <param name="id">O ID do treino a ser recuperado.</param>
        /// <param name="ct">O Token usado para cancelar a operação assíncrona.</param>
        /// <returns>O treino com o identificador especificado, ou <c>null</c> se nenhum treino correspondente for encontrado.</returns>
        public override async Task<Workout?> GetByIdAsync(long id, CancellationToken ct)
        {
            // Inclui os exercícios e suas séries planejadas, garantindo que a consulta seja eficiente e evite problemas de desempenho.
            return await _context.Set<Workout>()
                .Include(w => w.Exercises)
                    .ThenInclude(e => e.Exercise)      // para o ExerciseName da response
                .Include(w => w.Exercises)
                    .ThenInclude(e => e.PlannedSets)   // para as séries
                .AsSplitQuery()                         // evita a explosão cartesiana de dois Includes de coleção
                .FirstOrDefaultAsync(w => w.Id == id, ct);
        }

        public async Task<IReadOnlyList<Workout>> ListActiveAsync(CancellationToken ct)
        {
            return await _context.Set<Workout>().AsNoTracking().Where(x => x.IsArchived == false).ToListAsync(ct);
        }
    }
}
