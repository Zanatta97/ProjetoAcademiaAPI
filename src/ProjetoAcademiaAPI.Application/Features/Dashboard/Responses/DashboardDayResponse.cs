using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.Dashboard.Responses
{
    public sealed record DashboardDayResponse(
        DateOnly Date,
        IReadOnlyList<long> PlannedWorkoutIds,
        IReadOnlyList<DaySessionResponse> Sessions,
        int CardioMinutesCompleted
        );
}
