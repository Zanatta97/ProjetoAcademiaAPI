using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.Dashboard.Requests
{
    public sealed record GetAllExercisesProgressRequest(
        bool IncludeArchivedExercises,
        DateOnly StartDate,
        DateOnly EndDate
        );
}
