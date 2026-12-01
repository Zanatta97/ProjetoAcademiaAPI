using ProjetoAcademiaAPI.Application.Features.WorkoutSessions.Mappings;
using ProjetoAcademiaAPI.Application.Features.WorkoutSessions.Responses;
using ProjetoAcademiaAPI.Application.Interfaces.Repositories;
using ProjetoAcademiaAPI.Domain.Common;
using ProjetoAcademiaAPI.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.WorkoutSessions.UseCases
{
    public sealed class GetWorkoutSessionUseCase(IWorkoutSessionRepository repository)
    {
        public async Task<WorkoutSessionResponse> ExecuteAsync(long id, CancellationToken ct)
        {
            var workoutSession = await repository.GetByIdAsync(id, ct)
                ?? throw new NotFoundException(Messages.WorkoutSessionNotFount);
            return workoutSession.ToResponse();
        }
    }
}
