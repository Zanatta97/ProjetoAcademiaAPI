using ProjetoAcademiaAPI.Application.Features.Workouts.Mappings;
using ProjetoAcademiaAPI.Application.Features.Workouts.Responses;
using ProjetoAcademiaAPI.Application.Interfaces.Repositories;
using ProjetoAcademiaAPI.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.Workouts.UseCases
{
    public sealed class UnarchiveWorkoutUserCase(IWorkoutRepository workouts, IUnitOfWork unitOfWork)
    {
        public async Task<WorkoutResponse> ExecuteAsync(long workoutId, CancellationToken ct)
        {
            var existingWorkout = await workouts.GetByIdAsync(workoutId, ct)
                ?? throw new NotFoundException($"Treino com ID {workoutId} não encontrado.");

            existingWorkout.Unarchive();

            await unitOfWork.SaveChangesAsync(ct);

            return existingWorkout.ToResponse();
        }
    }
}
