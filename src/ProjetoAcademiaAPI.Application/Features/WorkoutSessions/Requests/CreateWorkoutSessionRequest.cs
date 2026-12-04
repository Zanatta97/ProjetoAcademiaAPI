using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.WorkoutSessions.Requests
{
    public sealed record CreateWorkoutSessionRequest(
        Guid ClientId,
        long WorkoutId,
        DateTimeOffset StartedAt,
        DateTimeOffset FinishedAt,
        string? Observations,
        List<SessionSetRequest> Sets
        );
}
