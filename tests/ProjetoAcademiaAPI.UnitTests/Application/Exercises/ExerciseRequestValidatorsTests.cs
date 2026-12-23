using FluentAssertions;
using FluentValidation.Results;
using ProjetoAcademiaAPI.Application.Features.Exercises.Requests;
using ProjetoAcademiaAPI.Application.Features.Exercises.Validators;
using ProjetoAcademiaAPI.Domain.Common;
using ProjetoAcademiaAPI.Domain.Enums;
using ProjetoAcademiaAPI.UnitTests.Helpers;

namespace ProjetoAcademiaAPI.UnitTests.Application.Exercises
{
    /// <summary>Criação e edição têm as mesmas regras: os casos ficam aqui e rodam para os dois validators.</summary>
    public abstract class ExerciseRequestValidatorTests
    {
        protected abstract ValidationResult Validate(string name, MuscleGroup muscleGroup, string? observations);

        [Fact]
        public void Validate_ShouldAcceptValuesAtTheLimit()
        {
            Validate(new string('a', FieldLenghts.Name), MuscleGroup.Chest, new string('a', FieldLenghts.Observations))
                .IsValid.Should().BeTrue();
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public void Validate_ShouldReject_WhenNameIsBlank(string name)
        {
            Validate(name, MuscleGroup.Chest, null).ShouldOnlyFailWith("Name", Messages.ValidationExerciseNameEmpty);
        }

        [Fact]
        public void Validate_ShouldReject_WhenNameIsTooLong()
        {
            Validate(new string('a', FieldLenghts.Name + 1), MuscleGroup.Chest, null)
                .ShouldOnlyFailWith("Name", Messages.ValidationExerciseNameLenght);
        }

        [Fact]
        public void Validate_ShouldReject_WhenMuscleGroupIsUnknown()
        {
            Validate("Rosca", (MuscleGroup)99, null)
                .ShouldOnlyFailWith("MuscleGroup", Messages.ValidationExerciseMuscleGroupInvalid);
        }

        [Fact]
        public void Validate_ShouldReject_WhenObservationsAreTooLong()
        {
            Validate("Rosca", MuscleGroup.Biceps, new string('a', FieldLenghts.Observations + 1))
                .ShouldOnlyFailWith("Observations",
                    Messages.ValidationObservationsTooLong.WithMaxLength(FieldLenghts.Observations));
        }
    }

    public sealed class CreateExerciseRequestValidatorTests : ExerciseRequestValidatorTests
    {
        protected override ValidationResult Validate(string name, MuscleGroup muscleGroup, string? observations) =>
            new CreateExerciseRequestValidator().Validate(new CreateExerciseRequest(name, muscleGroup, observations));
    }

    public sealed class UpdateExerciseRequestValidatorTests : ExerciseRequestValidatorTests
    {
        protected override ValidationResult Validate(string name, MuscleGroup muscleGroup, string? observations) =>
            new UpdateExerciseRequestValidator().Validate(new UpdateExerciseRequest(name, muscleGroup, observations));
    }

    public sealed class ListExercisesRequestValidatorTests
    {
        private readonly ListExercisesRequestValidator _validator = new();

        [Fact]
        public void Validate_ShouldAcceptRequestWithoutFilters()
        {
            _validator.Validate(new ListExercisesRequest(null, null)).IsValid.Should().BeTrue();
        }

        [Fact]
        public void Validate_ShouldReject_WhenSearchIsTooLong()
        {
            _validator.Validate(new ListExercisesRequest(new string('a', FieldLenghts.Name + 1), null))
                .ShouldOnlyFailWith("Search", Messages.ValidationExerciseSearchTooLong.WithMaxLength(FieldLenghts.Name));
        }

        [Fact]
        public void Validate_ShouldReject_WhenMuscleGroupIsUnknown()
        {
            _validator.Validate(new ListExercisesRequest(null, (MuscleGroup)99))
                .ShouldOnlyFailWith("MuscleGroup", Messages.ValidationExerciseMuscleGroupInvalid);
        }
    }
}
