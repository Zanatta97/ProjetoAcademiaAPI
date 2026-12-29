using ProjetoAcademiaAPI.Application.Features.Workouts.Mappings;
using ProjetoAcademiaAPI.Application.Features.Workouts.Responses;
using ProjetoAcademiaAPI.Application.Interfaces.Repositories;
using ProjetoAcademiaAPI.Domain.Common;
using ProjetoAcademiaAPI.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.Workouts.UseCases
{
    public sealed class GetLastPerformanceUseCase(IWorkoutRepository workouts, IWorkoutSessionRepository sessions)
    {
        public async Task<IReadOnlyList<LastPerformanceResponse>> ExecuteAsync(long workoutId, CancellationToken ct)
        {
            var existingWorkout = await workouts.GetByIdReadOnlyAsync(workoutId, ct)
                ?? throw new NotFoundException(Messages.WorkoutNotFound);

            var sets = await sessions.ListLastSetsByWorkoutAsync(workoutId, ct);

            return sets.ToLastPerformance();
        }
    }
}
