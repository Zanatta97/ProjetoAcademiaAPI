using ProjetoAcademiaAPI.Application.Features.Exercises.Mappings;
using ProjetoAcademiaAPI.Application.Features.Exercises.Responses;
using ProjetoAcademiaAPI.Application.Interfaces.Repositories;
using ProjetoAcademiaAPI.Domain.Common;
using ProjetoAcademiaAPI.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.Exercises.UseCases
{
    public sealed class UnarchiveExerciseUseCase(IExerciseRepository repository, IUnitOfWork unitOfWork)
    {
        public async Task<ExerciseResponse> ExecuteAsync(long id, CancellationToken ct)
        {
            var exercise = await repository.GetByIdAsync(id, ct)
                ?? throw new NotFoundException(Messages.ExerciseNotFount);

            exercise.Unarchive();

            await unitOfWork.SaveChangesAsync(ct);

            return exercise.ToResponse();


        }
    }
}
