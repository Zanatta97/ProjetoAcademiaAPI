using FluentValidation;
using ProjetoAcademiaAPI.Application.Features.Dashboard.Requests;
using ProjetoAcademiaAPI.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.Dashboard.Validators
{
    public sealed class GetExerciseProgressRequestValidator : AbstractValidator<GetExerciseProgressRequest>
    {
        public GetExerciseProgressRequestValidator()
        {
            RuleFor(x => x.EndDate)
                .GreaterThanOrEqualTo(x => x.StartDate)
                .WithMessage(Messages.StartTimeCannotBeAfterEndTime);
        }
    }
}
