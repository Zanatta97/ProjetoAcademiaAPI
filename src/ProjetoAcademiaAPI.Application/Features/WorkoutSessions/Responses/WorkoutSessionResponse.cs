using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.WorkoutSessions.Responses
{
    public sealed record WorkoutSessionResponse(
        long Id,
        Guid ClientId,
        long WorkoutId,
        DateTimeOffset StartedAt,
        DateTimeOffset FinishedAt,
        int DurationSeconds,
        decimal TotalVolumeKg,
        string? Observations,
        IReadOnlyCollection<SessionSetResponse> Sets
    );
}
