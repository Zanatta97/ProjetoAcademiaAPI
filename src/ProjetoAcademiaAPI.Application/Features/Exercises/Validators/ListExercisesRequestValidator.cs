using FluentValidation;
using ProjetoAcademiaAPI.Application.Features.Exercises.Requests;
using ProjetoAcademiaAPI.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.Exercises.Validators
{
    public sealed class ListExercisesRequestValidator : AbstractValidator<ListExercisesRequest>
    {
        public ListExercisesRequestValidator()
        {
            RuleFor(x => x.Search)
                .MaximumLength(FieldLenghts.Name)
                .WithMessage(Messages.ValidationExerciseSearchTooLong);

            // A query string aceita número no enum: sem esta regra, ?muscleGroup=99 passaria.
            RuleFor(x => x.MuscleGroup)
                .IsInEnum()
                .WithMessage(Messages.ValidationExerciseMuscleGroupInvalid)
                .When(x => x.MuscleGroup is not null);
        }
    }
}
