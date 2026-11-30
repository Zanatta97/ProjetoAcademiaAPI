using ProjetoAcademiaAPI.Application.Features.Exercises.Mappings;
using ProjetoAcademiaAPI.Application.Features.Exercises.Responses;
using ProjetoAcademiaAPI.Application.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.Exercises.UseCases
{
    public sealed class ListExercisesUseCase(IExerciseRepository repository)
    {
        public async Task<IEnumerable<ExerciseResponse>> ExecuteAsync(CancellationToken ct)
        {
            var exercises = await repository.GetAllAsync(ct);

            return exercises.Select(e => e.ToResponse());
        }
    }
}
