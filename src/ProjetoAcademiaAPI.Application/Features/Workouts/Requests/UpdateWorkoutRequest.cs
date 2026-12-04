using ProjetoAcademiaAPI.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.Workouts.Requests
{
    public sealed record UpdateWorkoutRequest(
        string Name,
        string? Observations,
        DaysOfWeek DaysOfWeek,
        IReadOnlyList<WorkoutExerciseRequest> Exercises);
}
