using ProjetoAcademiaAPI.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.WorkoutSessions.Requests
{
    public sealed record SessionSetRequest(
        long ExerciseId,
        long? PlannedSetId,
        SetType SetType,
        decimal? Weight,
        WeightType? WeightType,
        int Reps,
        DateTimeOffset CompletedAt,
        string? Observations
        );
}
