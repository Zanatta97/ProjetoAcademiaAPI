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
        public async Task<IEnumerable<WorkoutSummaryResponse>> ExecuteAsync(bool includeArchived, CancellationToken ct)
        {
            var existingWorkouts = includeArchived
                ? await workouts.ListIncludingArchivedAsync(ct)
                : await workouts.ListAsync(ct);

            return existingWorkouts.Select(w => w.ToSummaryResponse());
        }
    }
}
