using ProjetoAcademiaAPI.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.Workouts.Responses
{
    public sealed record WorkoutSummaryResponse(
        long Id,
        string Name,
        DaysOfWeek DaysOfWeek);

}
