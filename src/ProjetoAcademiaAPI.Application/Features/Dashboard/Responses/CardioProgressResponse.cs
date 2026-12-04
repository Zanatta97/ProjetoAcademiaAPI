using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.Dashboard.Responses
{
    public sealed record CardioProgressResponse(
        int MinutesCompleted,
        int GoalMinutes,
        int SessionCount
    );
}
