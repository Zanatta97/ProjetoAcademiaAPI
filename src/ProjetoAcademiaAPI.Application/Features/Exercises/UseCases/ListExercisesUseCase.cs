using FluentValidation;
using ProjetoAcademiaAPI.Application.Common;
using ProjetoAcademiaAPI.Application.Features.Exercises.Mappings;
using ProjetoAcademiaAPI.Application.Features.Exercises.Requests;
using ProjetoAcademiaAPI.Application.Features.Exercises.Responses;
using ProjetoAcademiaAPI.Application.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.Exercises.UseCases
{
    public sealed class ListExercisesUseCase(
        IExerciseRepository repository,
        IValidator<ListExercisesRequest> validator
        )
    {
        public async Task<PagedResponse<ExerciseResponse>> ExecuteAsync(ListExercisesRequest request, PaginationParameters paging, CancellationToken ct)
        {
            await validator.ValidateAndThrowAsync(request, ct);

            var page = request.IncludeArchived
                ? await repository.ListIncludingArchivedAsync(request.Search, request.MuscleGroup, paging, ct)
                : await repository.ListAsync(request.Search, request.MuscleGroup, paging, ct);

            return page.Map(e => e.ToResponse());
        }
    }
}
