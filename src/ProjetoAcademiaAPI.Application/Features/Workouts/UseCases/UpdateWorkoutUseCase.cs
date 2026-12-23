using FluentValidation;
using ProjetoAcademiaAPI.Application.Features.Workouts.Mappings;
using ProjetoAcademiaAPI.Application.Features.Workouts.Requests;
using ProjetoAcademiaAPI.Application.Features.Workouts.Responses;
using ProjetoAcademiaAPI.Application.Interfaces;
using ProjetoAcademiaAPI.Application.Interfaces.Repositories;
using ProjetoAcademiaAPI.Domain.Entities;
using ProjetoAcademiaAPI.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.Workouts.UseCases
{
    public sealed class UpdateWorkoutUseCase(
        IWorkoutRepository workouts,
        IExerciseRepository exercises,
        IUnitOfWork unitOfWork,
        IValidator<UpdateWorkoutRequest> validator)
    {
        public async Task<WorkoutResponse> ExecuteAsync(long workoutId, UpdateWorkoutRequest request, CancellationToken ct)
        {

            await validator.ValidateAndThrowAsync(request, ct);

            var existingWorkout = await workouts.GetByIdAsync(workoutId, ct);

            if (existingWorkout == null)
            {
                throw new NotFoundException($"Treino com ID {workoutId} não encontrado.");
            }

            var exerciseIds = request.Exercises.Select(e => e.ExerciseId).Distinct();
            if (!await exercises.AllExistsAsync(exerciseIds, ct))
            {
                throw new NotFoundException("Um ou mais exercícios informados não existem.");
            }

            existingWorkout.Update(request.Name, request.DaysOfWeek, request.Observations);

            existingWorkout.ClearExercises();

            foreach (var item in request.Exercises)
            {
                var workoutExercise = existingWorkout.AddExercise(item.ExerciseId, item.RestSeconds, item.Observations);

                foreach (var set in item.PlannedSets)
                {
                    workoutExercise.AddPlannedSet(set.Quantity, set.SetType, set.TargetRepsMin, set.TargetRepsMax, set.DropTargetReps);
                }
            }

            await unitOfWork.SaveChangesAsync(ct);

            var updated = await workouts.GetByIdAsync(workoutId, ct);

            return updated!.ToResponse();

        }
    }
}
