using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.Dashboard.Requests
{
    public sealed record GetExerciseProgressRequest(
        DateOnly StartDate,
        DateOnly EndDate
        );
}
