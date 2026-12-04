using FluentValidation;
using ProjetoAcademiaAPI.Application.Common;
using ProjetoAcademiaAPI.Application.Features.Dashboard.Requests;
using ProjetoAcademiaAPI.Application.Features.Dashboard.Responses;
using ProjetoAcademiaAPI.Application.Features.Workouts.Mappings;
using ProjetoAcademiaAPI.Application.Features.WorkoutSessions.Mappings;
using ProjetoAcademiaAPI.Application.Interfaces;
using ProjetoAcademiaAPI.Application.Interfaces.Repositories;
using ProjetoAcademiaAPI.Domain.Common;
using ProjetoAcademiaAPI.Domain.Entities;
using ProjetoAcademiaAPI.Domain.Enums;
using ProjetoAcademiaAPI.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.Dashboard.UseCases
{
    public sealed class GetWeeklyDashboardUseCase(
        IUserProfileRepository userProfileRepository,
        IWorkoutSessionRepository workoutSessionRepository,
        IWorkoutRepository workoutRepository,
        ICardioSessionRepository cardioSessionRepository,
        ICurrentUser currentUser
        )
    { 
        public async Task<WeeklyDashboardResponse> ExecuteAsync(GetWeeklyDashboardRequest request, CancellationToken ct)
        {
            var userProfile = await userProfileRepository.GetByIdReadOnlyAsync(currentUser.UserId, ct)
                ?? new UserProfile(currentUser.UserId);

            //Converte o fuso horário do usuário para TimeZoneInfo, para poder calcular as datas corretamente
            var timeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById(userProfile.TimeZone);

            //Calcula o período da semana a partir da data informada ou da data atual
            var weekStart = DateTimeConversionHelper.MondayOf(request.StartDate ?? DateTimeConversionHelper.Today(timeZoneInfo));
            var weekEnd = weekStart.AddDays(6);
            var periodStart = DateTimeConversionHelper.StartOfDayUtc(weekStart, timeZoneInfo);
            var periodEnd = DateTimeConversionHelper.StartOfDayUtc(weekStart.AddDays(7), timeZoneInfo);

            //Dados das sessões de treino e cardio concluídas na semana
            var sessions = await workoutSessionRepository.GetByPeriodAsync(periodStart, periodEnd, ct);
            var cardios = await cardioSessionRepository.GetByPeriodAsync(periodStart, periodEnd, ct);

            //Dados dos treinos planejados para a semana
            var workouts = await workoutRepository.ListWithChildrenAsync(ct);


            var days = BuildDays(weekStart, timeZoneInfo, workouts, sessions, cardios);

            var workoutSeconds = sessions.Sum(w => w.DurationSeconds);
            var cardioSeconds = cardios.Sum(c => c.DurationSeconds);


            var response = new WeeklyDashboardResponse(
                WeekStart: weekStart,
                WeekEnd: weekEnd,
                TimeZone: userProfile.TimeZone,
                Workouts: new WorkoutCountResponse(
                    Planned: days.Sum(d => d.PlannedWorkoutIds.Count),
                    Completed: days.Sum(d => d.Sessions.Count)),
                WeekTotalVolumeKg: sessions.Sum(w => w.TotalVolumeKg),
                PreviousWeekTotalVolumeKg: await workoutSessionRepository.SumVolumeByPeriodAsync(periodStart.AddDays(-7), 
                                                                                                 periodEnd.AddDays(-7),
                                                                                                 ct),
                CardioProgress: new CardioProgressResponse(
                    MinutesCompleted: days.Sum(d => d.CardioMinutesCompleted),
                    GoalMinutes: userProfile.WeeklyCardioGoalMinutes,
                    SessionCount: cardios.Count()),
                ActiveWorkoutTimeSeconds: workoutSeconds,
                TotalActiveTimeSeconds: workoutSeconds + cardioSeconds,
                WeeklyWorkouts: workouts.Select(w => w.ToResponse()).ToList(),
                Days: days
            );

            return response;
        }

        /// <summary>
        /// Monta a lista de dias da semana, com os treinos planejados, sessões concluídas e minutos de cardio.
        /// </summary>
        /// <param name="weekStart">A data do primeiro dia da semana.</param>
        /// <param name="tz">O fuso horário do usuário.</param>
        /// <param name="workouts">Os treinos planejados para a semana.</param>
        /// <param name="sessions">As sessões de treino concluídas durante a semana.</param>
        /// <param name="cardios">As sessões de cardio usadas para calcular os minutos de cardio concluídos para cada dia.</param>
        private static List<DashboardDayResponse> BuildDays(
            DateOnly weekStart,
            TimeZoneInfo tz,
            IReadOnlyList<Workout> workouts,
            IEnumerable<WorkoutSession> sessions,
            IEnumerable<CardioSession> cardios
            )
        {
            //Agrupa as sessões de treino e cardio por dia, considerando o fuso horário do usuário
            var sessionsByDay = sessions.ToLookup(s => DateTimeConversionHelper.ToLocalDate(s.StartedAt, tz));
            var cardiosByDay = cardios.ToLookup(c => DateTimeConversionHelper.ToLocalDate(c.StartedAt, tz));

            //Cria a lista de dias da semana, com os treinos planejados, sessões concluídas e minutos de cardio
            return Enumerable.Range(0, 7)
                .Select(offset =>
                {
                    //Calcula a data do dia da semana, a partir da segunda-feira
                    var date = weekStart.AddDays(offset);

                    //Calcula a flag do dia da semana, para filtrar os treinos planejados
                    var flag = (DaysOfWeek)(1 << (int)date.DayOfWeek);

                    //Cria o objeto de resposta do dia, com os treinos planejados, sessões concluídas e minutos de cardio
                    return new DashboardDayResponse(
                        Date: date,
                        PlannedWorkoutIds: workouts
                            .Where(w => (w.DaysOfWeek & flag) != 0)
                            .Select(w => w.Id)
                            .ToList(),
                        Sessions: sessionsByDay[date]
                            .OrderBy(s => s.StartedAt)
                            .Select(s => new DaySessionResponse(
                                s.Id,
                                s.ClientId,
                                s.WorkoutId,
                                s.StartedAt,
                                s.DurationSeconds,
                                s.TotalVolumeKg,
                                s.Sets.Count(set => set.IsPersonalRecord)))
                            .ToList(),
                        CardioMinutesCompleted: cardiosByDay[date].Sum(c => c.DurationSeconds) / 60);
                }).ToList();
        }
    }
}
