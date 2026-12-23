using FluentValidation;
using ProjetoAcademiaAPI.Application.Features.Workouts.Requests;
using ProjetoAcademiaAPI.Domain.Common;
using ProjetoAcademiaAPI.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.Workouts.Validators
{
    public sealed class WorkoutExerciseRequestValidator : AbstractValidator<WorkoutExerciseRequest>
    {
        public WorkoutExerciseRequestValidator()
        {
            RuleFor(e => e.RestSeconds)
                    .GreaterThan(0)
                    .WithMessage(Messages.ValidationWorkoutExerciseRestZero);

            RuleFor(e => e.Observations)
                    .MaximumLength(FieldLenghts.Observations)
                    .WithMessage(Messages.ValidationObservationsTooLong);

            RuleFor(e => e.PlannedSets)
                .NotNull().WithMessage(Messages.ValidationWorkoutExercisePlannedSetsNull);

            RuleForEach(e => e.PlannedSets)
                .NotNull().WithMessage(Messages.ValidationPlannedSetNull)
                .SetValidator(new PlannedSetRequestValidator());
        }
    }
}
