using FluentValidation;
using ProjetoAcademiaAPI.Application.Features.Workouts.Requests;
using ProjetoAcademiaAPI.Domain.Common;
using ProjetoAcademiaAPI.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.Workouts.Validators
{
    public sealed class PlannedSetRequestValidator : AbstractValidator<PlannedSetRequest>
    {
        public PlannedSetRequestValidator()
        {
            RuleFor(s => s.Quantity)
                .GreaterThan(0)
                .WithMessage(Messages.ValidationPlannedSetsQuantityZero);

            RuleFor(s => s.TargetRepsMin)
                .GreaterThan(0)
                .WithMessage(Messages.ValidationPlannedSetsRepsTargetMinZero);

            RuleFor(s => s.TargetRepsMax)
                .GreaterThan(s => s.TargetRepsMin)
                .WithMessage(Messages.ValidationPlannedSetsRepsTargetMaxRange);

            RuleFor(x => x.SetType)
                .IsInEnum()
                .WithMessage(Messages.ValidationPlannedSetTypeInvalid);

            RuleFor(s => s.DropTargetReps)
                    .Cascade(CascadeMode.Stop)
                    .NotNull()
                        .WithMessage(Messages.DropSetRequiresDropTargetReps)
                    .Must(reps => reps!.Length > 1)
                        .WithMessage(Messages.ValidationPlannedSetsDropRepsEmpty)
                    .When(s => s.SetType == SetType.Drop);

            RuleForEach(s => s.DropTargetReps)
                .GreaterThan(0)
                    .WithMessage(Messages.ValidationPlannedSetsDropRepsZero)
                .When(s => s.SetType == SetType.Drop);
        }
    }
}
