using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.UserProfiles.Responses
{
    public sealed record UserProfileBMIResponse(
        DateOnly LastWeightDate,
        decimal LastWeightKg,
        decimal BMI
        );
}
