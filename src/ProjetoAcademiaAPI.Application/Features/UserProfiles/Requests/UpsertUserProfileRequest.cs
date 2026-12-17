using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.UserProfiles.Requests
{
    public sealed record UpsertUserProfileRequest(
        string? Name,
        int? HeightCm,
        int WeeklyCardioGoalMinutes,
        int DefaultRestTimeSeconds,
        string TimeZone);
}
