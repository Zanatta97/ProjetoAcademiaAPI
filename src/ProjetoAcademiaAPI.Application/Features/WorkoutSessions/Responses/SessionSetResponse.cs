using ProjetoAcademiaAPI.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.WorkoutSessions.Responses
{
    public sealed record SessionSetResponse(
        long WorkoutSessionId,
        long ExerciseId,
        long? PlannedSetId,
        int Order,
        SetType SetType,
        decimal Weight,
        WeightType WeightType,
        decimal? WeightKg,
        int Reps,
        DateTimeOffset CompletedAt,
        string? Observations,
        bool IsPersonalRecord
        );
}
