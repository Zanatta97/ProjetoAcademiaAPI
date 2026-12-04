using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.Dashboard.Requests
{
    public sealed record GetExerciseProgressRequest(
        long ExerciseId,
        DateOnly StartDate,
        DateOnly EndDate
        );
}
