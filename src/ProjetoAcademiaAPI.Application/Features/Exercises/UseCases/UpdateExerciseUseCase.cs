using FluentValidation;
using ProjetoAcademiaAPI.Application.Features.Exercises.Mappings;
using ProjetoAcademiaAPI.Application.Features.Exercises.Requests;
using ProjetoAcademiaAPI.Application.Features.Exercises.Responses;
using ProjetoAcademiaAPI.Application.Interfaces;
using ProjetoAcademiaAPI.Application.Interfaces.Repositories;
using ProjetoAcademiaAPI.Domain.Common;
using ProjetoAcademiaAPI.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.Exercises.UseCases
{
    public sealed class UpdateExerciseUseCase(IExerciseRepository repository,
        IUnitOfWork unitOfWork,
        ICurrentUser currentUser,
        IValidator<UpdateExerciseRequest> validator)
    {
        public async Task<ExerciseResponse> ExecuteAsync(long id, UpdateExerciseRequest request, CancellationToken ct)
        {
            await validator.ValidateAndThrowAsync(request);

            var existingExercise = await repository.GetByIdAsync(id, ct)
                ?? throw new NotFoundException(Messages.ExerciseNotFount);

            existingExercise.Update(request.Name, request.MuscleGroup, request.Observations);

            await unitOfWork.SaveChangesAsync(ct);

            var savedExercise = await repository.GetByIdReadOnlyAsync(existingExercise.Id, ct);

            return savedExercise!.ToResponse();

        }
    }
}
