using ProjetoAcademiaAPI.Application.Features.Workouts.Responses;
using ProjetoAcademiaAPI.Application.Features.WorkoutSessions.Responses;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.Dashboard.Responses
{
    public sealed record DaySessionResponse(
        long Id,
        Guid ClientId,
        long WorkoutId,
        DateTimeOffset StartedAt,
        int DurationSeconds,
        decimal TotalVolumeKg,
        int PersonalRecordCount
        );
}
