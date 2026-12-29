using FluentValidation;
using ProjetoAcademiaAPI.Application.Features.Workouts.Requests;
using ProjetoAcademiaAPI.Application.Features.Workouts.Responses;
using ProjetoAcademiaAPI.Application.Features.Workouts.Mappings;
using ProjetoAcademiaAPI.Application.Interfaces;
using ProjetoAcademiaAPI.Application.Interfaces.Repositories;
using ProjetoAcademiaAPI.Domain.Entities;
using ProjetoAcademiaAPI.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.Workouts.UseCases
{
    public sealed class CreateWorkoutUseCase(
        IWorkoutRepository workoutRepository,
        IExerciseRepository exercisesRepository,
        IUnitOfWork unitOfWork,
        ICurrentUser currentUser,
        IValidator<CreateWorkoutRequest> validator)
    {

        public async Task<WorkoutResponse> ExecuteAsync (CreateWorkoutRequest request, CancellationToken ct)
        {
            // Valida o request, lançando uma ValidationException caso haja erros de validação.
            await validator.ValidateAndThrowAsync(request, ct);

            //Verifica se todos os exercícios informados existem. Depende do banco de dados, então é feito aqui e não no validator.
            var exerciseIds = request.Exercises.Select(e => e.ExerciseId).Distinct();

            if (!await exercisesRepository.AllExistsAsync(exerciseIds, ct))
            {
                throw new NotFoundException("Um ou mais exercícios informados não existem.");
            }

            //Cria o treino e adiciona os exercícios e séries planejadas.
            var workout = new Workout(currentUser.UserId, request.Name, request.DaysOfWeek, request.Observations);

            foreach (var item in request.Exercises)
            {
                var workoutExercise = workout.AddExercise(item.ExerciseId, item.RestSeconds, item.Observations);

                foreach (var set in item.PlannedSets)
                {
                    workoutExercise.AddPlannedSet(set.Quantity, set.SetType, set.TargetRepsMin, set.TargetRepsMax, set.DropTargetReps);
                }
            }

            workoutRepository.Add(workout);
            await unitOfWork.SaveChangesAsync(ct);

            var savedWorkout = await workoutRepository.GetByIdAsync(workout.Id, ct);
            return savedWorkout!.ToResponse();

        }
    }
}
