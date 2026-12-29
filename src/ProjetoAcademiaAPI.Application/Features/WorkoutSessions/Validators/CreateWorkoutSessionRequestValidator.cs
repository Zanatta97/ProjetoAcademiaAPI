using FluentValidation;
using ProjetoAcademiaAPI.Application.Features.WorkoutSessions.Requests;
using ProjetoAcademiaAPI.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.WorkoutSessions.Validators
{
    public sealed class CreateWorkoutSessionRequestValidator : AbstractValidator<CreateWorkoutSessionRequest>
    {
        private static readonly TimeSpan ClockTolerance = TimeSpan.FromMinutes(5);
        public CreateWorkoutSessionRequestValidator()
        {
            RuleFor(w => w.ClientId)
                .NotEqual(Guid.Empty).WithMessage(Messages.ValidationWorkoutSessionClientIdEmpty);

            RuleFor(w => w.WorkoutId)
                .NotEqual(0).WithMessage(Messages.ValidationWorkoutSessionWorkoutIdEmpty);

            RuleFor(w => w.StartedAt)
                .GreaterThan(DateTimeOffset.MinValue).WithMessage(Messages.ValidationWorkoutSessionStartedAtEmpty)
                .Must(NotBeInFuture).WithMessage(Messages.ValidationWorkoutSessionStartedAtFuture);

            RuleFor(w => w.FinishedAt)
                .GreaterThan(DateTimeOffset.MinValue).WithMessage(Messages.ValidationWorkoutSessionFinishedAtEmpty)
                .GreaterThan(w => w.StartedAt).WithMessage(Messages.ValidationWorkoutSessionFinishedAtBeforeStartedAt)
                .Must(NotBeInFuture).WithMessage(Messages.ValidationWorkoutSessionFinishedAtFuture);

            RuleFor(w => w.Observations)
                .MaximumLength(FieldLenghts.Observations).WithMessage(Messages.ValidationObservationsTooLong);

            RuleFor(w => w.Sets)
                .NotEmpty().WithMessage(Messages.ValidationWorkoutSessionSetsEmpty);

            RuleForEach(w => w.Sets)
                .NotNull().WithMessage(Messages.ValidationSessionSetNull)
                .SetValidator(new SessionSetRequestValidator())
                .Must((session, set) => set is null || (set.CompletedAt >= session.StartedAt && set.CompletedAt <= session.FinishedAt))
                .WithMessage(Messages.ValidationSessionSetCompletedAtOutsideSession);
        }

        private static bool NotBeInFuture(DateTimeOffset date) => date <= DateTimeOffset.UtcNow.Add(ClockTolerance);
    }
}
