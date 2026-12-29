using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using ProjetoAcademiaAPI.Application.Features.ApiLogs.UseCases;
using ProjetoAcademiaAPI.Application.Features.CardioSessions.UseCases;
using ProjetoAcademiaAPI.Application.Features.Dashboard.UseCases;
using ProjetoAcademiaAPI.Application.Features.Exercises.UseCases;
using ProjetoAcademiaAPI.Application.Features.UserProfiles.UseCases;
using ProjetoAcademiaAPI.Application.Features.WeightEntries.UseCases;
using ProjetoAcademiaAPI.Application.Features.Workouts.UseCases;
using ProjetoAcademiaAPI.Application.Features.WorkoutSessions.UseCases;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            ValidatorOptions.Global.LanguageManager.Culture = new System.Globalization.CultureInfo("pt-BR");

            //Adiciona todos os validadores do projeto de aplicação
            services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

            //Adiciona todos os casos de uso do projeto de aplicação
            //ApiLog
            services.AddScoped<GetApiLogByIdUseCase>();
            services.AddScoped<GetApiLogSettingsUseCase>();
            services.AddScoped<ListApiLogUseCase>();
            services.AddScoped<UpdateApiLogSettingsUseCase>();

            //CardioSession
            services.AddScoped<GetCardioSessionUseCase>();
            services.AddScoped<CreateCardioSessionUseCase>();
            services.AddScoped<ListCardioSessionUseCase>();

            //Dashboard
            services.AddScoped<GetWeeklyDashboardUseCase>();
            services.AddScoped<GetAllExercisesProgressUseCase>();
            services.AddScoped<GetExerciseProgressUseCase>();

            //Exercise
            services.AddScoped<ArchiveExerciseUseCase>();
            services.AddScoped<CreateExerciseUseCase>();
            services.AddScoped<GetExerciseUseCase>();
            services.AddScoped<ListExercisesUseCase>();
            services.AddScoped<UnarchiveExerciseUseCase>();
            services.AddScoped<UpdateExerciseUseCase>();

            //UserProfile
            services.AddScoped<GetUserProfileUseCase>();
            services.AddScoped<UpsertUserProfileUseCase>();
            services.AddScoped<GetUserBMIUseCase>();

            //WeightEntry
            services.AddScoped<CreateWeightEntryUseCase>();
            services.AddScoped<DeleteWeightEntryUseCase>();
            services.AddScoped<ListWeightEntryUseCase>();
            services.AddScoped<GetWeightEntryUseCase>();

            //Workout
            services.AddScoped<ArchiveWorkoutUseCase>();
            services.AddScoped<CreateWorkoutUseCase>();
            services.AddScoped<GetWorkoutByIdUseCase>();
            services.AddScoped<ListWorkoutsUseCase>();
            services.AddScoped<UnarchiveWorkoutUseCase>();
            services.AddScoped<UpdateWorkoutUseCase>();
            services.AddScoped<GetLastPerformanceUseCase>();

            //WorkoutSession
            services.AddScoped<CreateWorkoutSessionUseCase>();
            services.AddScoped<GetWorkoutSessionUseCase>();
            services.AddScoped<ListWorkoutSessionUseCase>();

            return services;
        }
    }
}
