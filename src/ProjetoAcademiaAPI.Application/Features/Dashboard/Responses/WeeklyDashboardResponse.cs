using ProjetoAcademiaAPI.Application.Features.Workouts.Responses;
using ProjetoAcademiaAPI.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.Dashboard.Responses
{
    public sealed record WeeklyDashboardResponse(
        DateOnly WeekStart,
        DateOnly WeekEnd,
        string TimeZone,
        WorkoutCountResponse Workouts,
        decimal WeekTotalVolumeKg,
        decimal PreviousWeekTotalVolumeKg,
        CardioProgressResponse CardioProgress,
        int ActiveWorkoutTimeSeconds,
        int TotalActiveTimeSeconds,
        IReadOnlyList<WorkoutResponse> WeeklyWorkouts,
        IReadOnlyList<DashboardDayResponse> Days
        );
}
