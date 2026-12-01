using ProjetoAcademiaAPI.Application.Features.WorkoutSessions.Mappings;
using ProjetoAcademiaAPI.Application.Features.WorkoutSessions.Responses;
using ProjetoAcademiaAPI.Application.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.WorkoutSessions.UseCases
{
    public sealed class ListWorkoutSessionUseCase(IWorkoutSessionRepository repository)
    {
        public async Task<IEnumerable<WorkoutSessionResponse>> ExecuteAsync(CancellationToken ct)
        {
            var workoutSessions = await repository.GetAllAsync(ct);
            return workoutSessions.Select(ws => ws.ToResponse());
        }
    }
}
