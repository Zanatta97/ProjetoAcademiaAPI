using FluentValidation;
using ProjetoAcademiaAPI.Application.Features.Exercises.Requests;
using ProjetoAcademiaAPI.Domain.Common;

namespace ProjetoAcademiaAPI.Application.Features.Exercises.Validators
{
    public sealed class UpdateExerciseRequestValidator : AbstractValidator<UpdateExerciseRequest>
    {
        public UpdateExerciseRequestValidator()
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
