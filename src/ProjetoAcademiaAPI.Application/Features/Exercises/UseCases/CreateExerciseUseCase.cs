using FluentValidation;
using ProjetoAcademiaAPI.Application.Features.Exercises.Mappings;
using ProjetoAcademiaAPI.Application.Features.Exercises.Requests;
using ProjetoAcademiaAPI.Application.Features.Exercises.Responses;
using ProjetoAcademiaAPI.Application.Interfaces;
using ProjetoAcademiaAPI.Application.Interfaces.Repositories;
using ProjetoAcademiaAPI.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.Exercises.UseCases
{
    public sealed class CreateExerciseUseCase(
        IExerciseRepository repository,
        IUnitOfWork unitOfWork,
        ICurrentUser currentUser,
        IValidator<CreateExerciseRequest> validator
        )
    {
        public async Task<ExerciseResponse> ExecuteAsync(CreateExerciseRequest request, CancellationToken ct)
        {
            await validator.ValidateAndThrowAsync(request, ct);

            var exercise = new Exercise(currentUser.UserId, request.Name, request.MuscleGroup, request.Observations);

            repository.Add(exercise);

            await unitOfWork.SaveChangesAsync(ct);

            var savedExercise = await repository.GetByIdReadOnlyAsync(exercise.Id, ct);

            return savedExercise!.ToResponse();



        }
    }
}
