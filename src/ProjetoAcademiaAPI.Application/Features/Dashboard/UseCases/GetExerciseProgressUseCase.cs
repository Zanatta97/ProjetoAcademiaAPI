using FluentValidation;
using ProjetoAcademiaAPI.Application.Common;
using ProjetoAcademiaAPI.Application.Features.Dashboard.Requests;
using ProjetoAcademiaAPI.Application.Features.Dashboard.Responses;
using ProjetoAcademiaAPI.Application.Interfaces;
using ProjetoAcademiaAPI.Application.Interfaces.Repositories;
using ProjetoAcademiaAPI.Domain.Common;
using ProjetoAcademiaAPI.Domain.Entities;
using ProjetoAcademiaAPI.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.Dashboard.UseCases
{
    public sealed class GetExerciseProgressUseCase(
        IWorkoutSessionRepository workoutSessions,
        IExerciseRepository exercises,
        IUserProfileRepository userProfiles,
        ICurrentUser currentUser,
        IValidator<GetExerciseProgressRequest> validator
        )
    {
        public async Task<GetExercisesProgressResponse> ExecuteAsync(GetExerciseProgressRequest request, CancellationToken ct)
        {
            await validator.ValidateAndThrowAsync(request, ct);

            var userProfile = await userProfiles.GetByIdAsync(currentUser.UserId, ct)
                ?? new UserProfile(currentUser.UserId);

            var exercise = await exercises.GetByIdAsync(request.ExerciseId, ct)
                ??throw new NotFoundException(Messages.ExerciseNotFound);

            var tz = TimeZoneInfo.FindSystemTimeZoneById(userProfile.TimeZone);

            var periodStart = DateTimeConversionHelper.StartOfDayUtc(request.StartDate, tz);
            var periodEnd = DateTimeConversionHelper.StartOfDayUtc(request.EndDate.AddDays(1), tz);

            var bestSets = await workoutSessions.ListBestSetsByPeriodAndExerciseAsync(
                periodStart,
                periodEnd,
                request.ExerciseId,
                ct
            );

            var progress = ExerciseProgressBuilder.BuildProgress(bestSets, tz);

            return new GetExercisesProgressResponse(exercise.Name, progress);
        }
    }
}
