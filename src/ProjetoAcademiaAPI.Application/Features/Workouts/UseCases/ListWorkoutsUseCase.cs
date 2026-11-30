using ProjetoAcademiaAPI.Application.Features.Workouts.Mappings;
using ProjetoAcademiaAPI.Application.Features.Workouts.Responses;
using ProjetoAcademiaAPI.Application.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.Workouts.UseCases
{
    public sealed class ListWorkoutsUseCase(IWorkoutRepository workouts)
    {
        public async Task<IEnumerable<WorkoutResponse>> ExecuteAsync(CancellationToken ct)
        {
            var existingWorkouts = await workouts.ListActiveAsync(ct);
            return existingWorkouts.Select(w => w.ToResponse());
        }
    }
}
