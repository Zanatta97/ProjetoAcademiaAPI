using FluentValidation;
using ProjetoAcademiaAPI.Application.Features.Workouts.Requests;
using ProjetoAcademiaAPI.Domain.Common;
using ProjetoAcademiaAPI.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.Workouts.Validators
{
    public sealed class UpdateWorkoutRequestValidator :  AbstractValidator<UpdateWorkoutRequest>
    {
        public UpdateWorkoutRequestValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage(Messages.ValidationWorkoutNameEmpty)
                .MaximumLength(FieldLenghts.Name).WithMessage(Messages.ValidationWorkoutNameLenght);

            RuleFor(x => x.Observations)
                .MaximumLength(FieldLenghts.Observations).WithMessage(Messages.ValidationObservationsTooLong);

            RuleFor(x => x.Exercises)
                .NotEmpty().WithMessage(Messages.ValidationWorkoutExercisesEmpty);

            RuleForEach(x => x.Exercises)
                .NotNull().WithMessage(Messages.ValidationWorkoutExerciseNull)
                .SetValidator(new WorkoutExerciseRequestValidator());

            RuleFor(x => x.DaysOfWeek)
                .IsInEnum()
                .WithMessage(Messages.ValidationWorkoutDaysOfWeekInvalid);

        }
    }
}
