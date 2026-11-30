using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.UserProfiles.Requests
{
    public sealed record UpsertUserProfileRequest(
        int? HeightCm,
        int WeeklyCardioGoalMinutes,
        int DefaultRestTimeSeconds,
        string TimeZone);
}
