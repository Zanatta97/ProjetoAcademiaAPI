using FluentValidation;
using ProjetoAcademiaAPI.Application.Common;
using ProjetoAcademiaAPI.Application.Features.Dashboard.Requests;
using ProjetoAcademiaAPI.Application.Features.Dashboard.Responses;
using ProjetoAcademiaAPI.Application.Interfaces;
using ProjetoAcademiaAPI.Application.Interfaces.Repositories;
using ProjetoAcademiaAPI.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.Dashboard.UseCases
{
    public sealed class GetAllExercisesProgressUseCase(
        IExerciseRepository exercises,
        ICurrentUser currentUser,
        IUserProfileRepository userProfiles,
        IWorkoutSessionRepository workoutSessions,
        IValidator<GetAllExercisesProgressRequest> validator
        )
    {
        public async Task<IReadOnlyList<GetExercisesProgressResponse>> ExecuteAsync(GetAllExercisesProgressRequest request, CancellationToken ct)
        {
            await validator.ValidateAndThrowAsync(request, ct);

            var userProfile = await userProfiles.GetByIdReadOnlyAsync(currentUser.UserId, ct)
                ?? new UserProfile(currentUser.UserId);

            var tz = TimeZoneInfo.FindSystemTimeZoneById(userProfile.TimeZone);

            var periodStart = DateTimeConversionHelper.StartOfDayUtc(request.StartDate, tz);
            var periodEnd = DateTimeConversionHelper.StartOfDayUtc(request.EndDate.AddDays(1), tz);

            //retorna os melhores sets de todos os exercícios no período especificado, sem filtrar por exercício
            var bestSets = await workoutSessions.ListBestSetsByPeriodAndExerciseAsync(
                periodStart,
                periodEnd,
                null,
                ct
            );

            //Busca os exercícios correspondentes aos IDs encontrados nos melhores sets, incluindo exercícios arquivados se solicitado
            var exercisesList = await exercises.ListByIdsAsync(bestSets.Select(s => s.ExerciseId), request.IncludeArchivedExercises, ct);

            //Indexa a lista por exercício evidando percorrer a lista multiplas vezes
            var setsByExercise = bestSets.ToLookup(s => s.ExerciseId);

            //Constrói a evolução de cada exercício, agrupando as séries por dia e mantendo a melhor de cada dia
            return exercisesList
                .Select(e => new GetExercisesProgressResponse(
                    e.Name,
                    ExerciseProgressBuilder.BuildProgress(setsByExercise[e.Id], tz)))
                .ToList();


        }
    }
}
