using FluentValidation;
using ProjetoAcademiaAPI.Application.Features.UserProfiles.Requests;
using ProjetoAcademiaAPI.Domain.Common;
using ProjetoAcademiaAPI.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.UserProfiles.Validators
{
    public sealed class UpsertUserProfileRequestValidator : AbstractValidator<UpsertUserProfileRequest>
    {
        public UpsertUserProfileRequestValidator()
        {
            RuleFor(x => x.Name)
                .MaximumLength(FieldLenghts.Name)
                .WithMessage(Messages.UserProfileNameTooLong);

            RuleFor(x => x.HeightCm)
                .InclusiveBetween(50, 300)
                .WithMessage(Messages.ValidationUserProfileHeightReage)
                .When(x => x.HeightCm.HasValue);

            RuleFor(x => x.WeeklyCardioGoalMinutes)
                .GreaterThanOrEqualTo(0).WithMessage(Messages.WeeklyCardioGoalMinutesCannotBeNegative);

            RuleFor(x => x.DefaultRestTimeSeconds)
                .GreaterThan(0)
                .WithMessage(Messages.DefaultRestTimeSecondsCannotBeNegative);

            RuleFor(x => x.TimeZone)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage(Messages.TimeZoneCannotBeNullOrEmpty)
                .Must(tz => TimeZoneInfo.TryFindSystemTimeZoneById(tz, out _))
                .WithMessage(Messages.ValidationUserProfileTimeZoneInvalid);

        }
    }
}
