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
        // Limite da coluna decimal(6,2). A conversão de lb para kg só diminui o valor, então vale para qualquer tipo de peso.
        private const decimal MaxWeight = 9999.99m;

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
                .GreaterThanOrEqualTo(0).WithMessage(Messages.ValidationSessionSetWeightNegative)
                .LessThanOrEqualTo(MaxWeight).WithMessage(Messages.ValidationSessionSetWeightTooHigh)
                .Must(HaveAtMostTwoDecimals).WithMessage(Messages.ValidationSessionSetWeightDecimals);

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

        //Compara o valor, e não a escala: zeros à direita (20,000) são válidos. Peso nulo é tratado pelo NotNull.
        private static bool HaveAtMostTwoDecimals(decimal? weight) => weight is null || decimal.Round(weight.Value, 2) == weight.Value;
    }
}
