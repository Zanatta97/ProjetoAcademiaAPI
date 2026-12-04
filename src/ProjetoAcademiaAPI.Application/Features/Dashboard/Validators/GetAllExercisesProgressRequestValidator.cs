using FluentValidation;
using ProjetoAcademiaAPI.Application.Features.Dashboard.Requests;
using ProjetoAcademiaAPI.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.Dashboard.Validators
{
    public sealed class GetAllExerciseProgressRequestValidator : AbstractValidator<GetAllExercisesProgressRequest>
    {
        public GetAllExerciseProgressRequestValidator()
        {
            RuleFor(x => x.IncludeArchivedExercises)
                .NotEmpty()
                .WithMessage(Messages.IncludeArchivedExercisesCannotBeEmpty);

            RuleFor(x => x.EndDate)
                .GreaterThanOrEqualTo(x => x.StartDate)
                .WithMessage(Messages.StartTimeCannotBeAfterEndTime);
        }
    }
}
