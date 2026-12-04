using FluentValidation;
using ProjetoAcademiaAPI.Application.Features.Exercises.Requests;
using ProjetoAcademiaAPI.Domain.Common;
using ProjetoAcademiaAPI.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.Exercises.Validators
{
    public sealed class CreateExerciseRequestValidator : AbstractValidator<CreateExerciseRequest>
    {
        public CreateExerciseRequestValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage(Messages.ValidationExerciseNameEmpty)
                .MaximumLength(FieldLenghts.Name)
                .WithMessage(Messages.ValidationExerciseNameLenght);

            RuleFor(x => x.MuscleGroup)
                .IsInEnum()
                .WithMessage(Messages.ValidationExerciseMuscleGroupInvalid);

            RuleFor(x => x.Observations)
                .MaximumLength(FieldLenghts.Observations)
                .WithMessage(Messages.ValidationObservationsTooLong);
        }
    }
}
