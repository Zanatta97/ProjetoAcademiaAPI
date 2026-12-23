using ProjetoAcademiaAPI.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.Dashboard.Responses
{
    public sealed record ExerciseProgressResponse(
        DateOnly RecordedDate,
        int Reps,
        decimal Weight,
        WeightType WeightType,
        decimal? WeightKg
        );
}
