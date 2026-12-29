using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.Workouts.Responses
{
    public sealed record LastPerformanceResponse(
        long ExerciseId,
        IReadOnlyList<LastSetResponse> Sets);
}
