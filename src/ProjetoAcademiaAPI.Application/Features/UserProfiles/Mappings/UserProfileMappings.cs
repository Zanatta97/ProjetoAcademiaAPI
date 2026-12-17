using ProjetoAcademiaAPI.Application.Features.UserProfiles.Responses;
using ProjetoAcademiaAPI.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.UserProfiles.Mappings
{
    public static class UserProfileMappings
    {
        public static UserProfileResponse ToResponse(this UserProfile userProfile) => new(
            userProfile.UserId,
            userProfile.Name,
            userProfile.HeightCm,
            userProfile.WeeklyCardioGoalMinutes,
            userProfile.DefaultRestTimeSeconds,
            userProfile.TimeZone);
    }
}
