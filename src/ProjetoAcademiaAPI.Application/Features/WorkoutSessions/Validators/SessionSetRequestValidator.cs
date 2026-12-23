using FluentValidation;
using ProjetoAcademiaAPI.Application.Features.WorkoutSessions.Requests;
using ProjetoAcademiaAPI.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.WorkoutSessions.Validators
{
    public sealed class SessionSetRequestValidator : AbstractValidator<SessionSetRequest>
    {
        public SessionSetRequestValidator()
        {
            RuleFor(s => s.ExerciseId)
                .NotEqual(0).WithMessage(Messages.ValidationSessionSetExerciseIdEmpty);

            RuleFor(s => s.PlannedSetId)
                .NotEqual(0).WithMessage(Messages.ValidationSessionSetPlannedSetIdInvalid);

            RuleFor(s => s.SetType)
                .IsInEnum().WithMessage(Messages.ValidationPlannedSetTypeInvalid);

            RuleFor(s => s.Weight)
                .NotNull().WithMessage(Messages.ValidationSessionSetWeightEmpty)
                .GreaterThanOrEqualTo(0).WithMessage(Messages.ValidationSessionSetWeightNegative);

            RuleFor(s => s.WeightType)
                .NotNull().WithMessage(Messages.ValidationSessionSetWeightTypeInvalid)
                .IsInEnum().WithMessage(Messages.ValidationSessionSetWeightTypeInvalid);

            RuleFor(s => s.Reps)
                .GreaterThan(0).WithMessage(Messages.ValidationSessionSetRepsZero);

            RuleFor(s => s.CompletedAt)
                .NotEmpty().WithMessage(Messages.ValidationSessionSetCompletedAtEmpty);

            RuleFor(s => s.Observations)
                .MaximumLength(FieldLenghts.Observations).WithMessage(Messages.ValidationObservationsTooLong);
        }
    }
}
