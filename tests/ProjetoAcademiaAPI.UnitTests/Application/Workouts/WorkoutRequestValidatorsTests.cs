using FluentAssertions;
using FluentValidation.Results;
using ProjetoAcademiaAPI.Application.Features.Workouts.Requests;
using ProjetoAcademiaAPI.Application.Features.Workouts.Validators;
using ProjetoAcademiaAPI.Domain.Common;
using ProjetoAcademiaAPI.Domain.Enums;
using ProjetoAcademiaAPI.UnitTests.Helpers;

namespace ProjetoAcademiaAPI.UnitTests.Application.Workouts
{
    /// <summary>Criação e edição têm as mesmas regras: os casos ficam aqui e rodam para os dois validators.</summary>
    public abstract class WorkoutRequestValidatorTests
    {
        protected abstract ValidationResult Validate(
            string name, string? observations, DaysOfWeek days, params WorkoutExerciseRequest[] exercises);

        private static WorkoutExerciseRequest ValidExercise() =>
            WorkoutTestBuilder.NewExerciseRequest(1, 90, WorkoutTestBuilder.NewPlannedSetRequest());

        [Theory]
        [InlineData(DaysOfWeek.None)]
        [InlineData(DaysOfWeek.Sunday)]
        [InlineData(DaysOfWeek.Monday | DaysOfWeek.Wednesday | DaysOfWeek.Friday)]
        [InlineData((DaysOfWeek)127)]
        public void Validate_ShouldAcceptAnyCombinationOfDays(DaysOfWeek days)
        {
            Validate("Treino A", null, days, ValidExercise()).IsValid.Should().BeTrue();
        }

        [Fact]
        public void Validate_ShouldReject_WhenDaysAreOutOfRange()
        {
            Validate("Treino A", null, (DaysOfWeek)128, ValidExercise())
                .ShouldOnlyFailWith("DaysOfWeek", Messages.ValidationWorkoutDaysOfWeekInvalid);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public void Validate_ShouldReject_WhenNameIsBlank(string name)
        {
            Validate(name, null, DaysOfWeek.Monday, ValidExercise())
                .ShouldOnlyFailWith("Name", Messages.ValidationWorkoutNameEmpty);
        }

        [Fact]
        public void Validate_ShouldReject_WhenNameIsTooLong()
        {
            Validate(new string('a', FieldLenghts.Name + 1), null, DaysOfWeek.Monday, ValidExercise())
                .ShouldOnlyFailWith("Name", Messages.ValidationWorkoutNameLenght);
        }

        [Fact]
        public void Validate_ShouldReject_WhenObservationsAreTooLong()
        {
            Validate("Treino A", new string('a', FieldLenghts.Observations + 1), DaysOfWeek.Monday, ValidExercise())
                .ShouldOnlyFailWith("Observations",
                    Messages.ValidationObservationsTooLong.WithMaxLength(FieldLenghts.Observations));
        }

        [Fact]
        public void Validate_ShouldReject_WhenThereAreNoExercises()
        {
            Validate("Treino A", null, DaysOfWeek.Monday)
                .ShouldOnlyFailWith("Exercises", Messages.ValidationWorkoutExercisesEmpty);
        }

        [Fact]
        public void Validate_ShouldPointToTheInvalidChild()
        {
            var invalid = WorkoutTestBuilder.NewExerciseRequest(2, 90, WorkoutTestBuilder.NewPlannedSetRequest(quantity: 0));

            Validate("Treino A", null, DaysOfWeek.Monday, ValidExercise(), invalid)
                .ShouldOnlyFailWith("Exercises[1].PlannedSets[0].Quantity", Messages.ValidationPlannedSetsQuantityZero);
        }

        [Fact]
        public void Validate_ShouldReject_WhenListHasNullItem()
        {
            Validate("Treino A", null, DaysOfWeek.Monday, ValidExercise(), null!)
                .ShouldOnlyFailWith("Exercises[1]", Messages.ValidationWorkoutExerciseNull);

            Validate("Treino A", null, DaysOfWeek.Monday, WorkoutTestBuilder.NewExerciseRequest(1, 90, [null!]))
                .ShouldOnlyFailWith("Exercises[0].PlannedSets[0]", Messages.ValidationPlannedSetNull);
        }

        [Fact]
        public void Validate_ShouldReject_WhenPlannedSetsAreMissing()
        {
            Validate("Treino A", null, DaysOfWeek.Monday, ValidExercise() with { PlannedSets = null! })
                .ShouldOnlyFailWith("Exercises[0].PlannedSets", Messages.ValidationWorkoutExercisePlannedSetsNull);
        }
    }

    public sealed class CreateWorkoutRequestValidatorTests : WorkoutRequestValidatorTests
    {
        protected override ValidationResult Validate(
            string name, string? observations, DaysOfWeek days, params WorkoutExerciseRequest[] exercises) =>
            new CreateWorkoutRequestValidator().Validate(new CreateWorkoutRequest(name, observations, days, exercises));
    }

    public sealed class UpdateWorkoutRequestValidatorTests : WorkoutRequestValidatorTests
    {
        protected override ValidationResult Validate(
            string name, string? observations, DaysOfWeek days, params WorkoutExerciseRequest[] exercises) =>
            new UpdateWorkoutRequestValidator().Validate(new UpdateWorkoutRequest(name, observations, days, exercises));
    }

    public sealed class WorkoutExerciseRequestValidatorTests
    {
        private readonly WorkoutExerciseRequestValidator _validator = new();

        [Fact]
        public void Validate_ShouldAcceptMissingRest()
        {
            _validator.Validate(WorkoutTestBuilder.NewExerciseRequest(restSeconds: null)).IsValid.Should().BeTrue();
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Validate_ShouldReject_WhenRestIsNotPositive(int restSeconds)
        {
            _validator.Validate(WorkoutTestBuilder.NewExerciseRequest(restSeconds: restSeconds))
                .ShouldOnlyFailWith("RestSeconds", Messages.ValidationWorkoutExerciseRestZero);
        }

        [Fact]
        public void Validate_ShouldLimitObservations()
        {
            var valid = WorkoutTestBuilder.NewExerciseRequest();

            _validator.Validate(valid with { Observations = null }).IsValid.Should().BeTrue();
            _validator.Validate(valid with { Observations = new string('a', FieldLenghts.Observations) }).IsValid.Should().BeTrue();
            _validator.Validate(valid with { Observations = new string('a', FieldLenghts.Observations + 1) })
                .ShouldOnlyFailWith("Observations",
                    Messages.ValidationObservationsTooLong.WithMaxLength(FieldLenghts.Observations));
        }
    }

    public sealed class PlannedSetRequestValidatorTests
    {
        private static readonly PlannedSetRequest Valid = WorkoutTestBuilder.NewPlannedSetRequest();
        private static readonly PlannedSetRequest Drop = Valid with { SetType = SetType.Drop, DropTargetReps = [10, 8] };

        private readonly PlannedSetRequestValidator _validator = new();

        [Fact]
        public void Validate_ShouldAcceptSingleNumberRangeAndDrop()
        {
            _validator.Validate(Valid).IsValid.Should().BeTrue();
            _validator.Validate(Valid with { TargetRepsMin = 6, TargetRepsMax = 8 }).IsValid.Should().BeTrue();
            _validator.Validate(Drop).IsValid.Should().BeTrue();
        }

        [Fact]
        public void Validate_ShouldReject_WhenQuantityIsZero()
        {
            _validator.Validate(Valid with { Quantity = 0 })
                .ShouldOnlyFailWith("Quantity", Messages.ValidationPlannedSetsQuantityZero);
        }

        [Fact]
        public void Validate_ShouldReject_WhenMinRepsIsZero()
        {
            _validator.Validate(Valid with { TargetRepsMin = 0 })
                .ShouldOnlyFailWith("TargetRepsMin", Messages.ValidationPlannedSetsRepsTargetMinZero);
        }

        [Theory]
        [InlineData(8)]
        [InlineData(7)]
        public void Validate_ShouldReject_WhenMaxRepsIsNotGreaterThanMinReps(int targetRepsMax)
        {
            _validator.Validate(Valid with { TargetRepsMin = 8, TargetRepsMax = targetRepsMax })
                .ShouldOnlyFailWith("TargetRepsMax", Messages.ValidationPlannedSetsRepsTargetMaxRange);
        }

        [Fact]
        public void Validate_ShouldReject_WhenSetTypeIsUnknown()
        {
            _validator.Validate(Valid with { SetType = (SetType)99 })
                .ShouldOnlyFailWith("SetType", Messages.ValidationPlannedSetTypeInvalid);
        }

        [Fact]
        public void Validate_ShouldReject_WhenDropSetHasNoDrops()
        {
            _validator.Validate(Drop with { DropTargetReps = null })
                .ShouldOnlyFailWith("DropTargetReps", Messages.DropSetRequiresDropTargetReps);
        }

        [Fact]
        public void Validate_ShouldReject_WhenDropSetHasSingleDrop()
        {
            _validator.Validate(Drop with { DropTargetReps = [10] })
                .ShouldOnlyFailWith("DropTargetReps", Messages.ValidationPlannedSetsDropRepsEmpty);
        }

        [Fact]
        public void Validate_ShouldReject_WhenDropHasZeroReps()
        {
            _validator.Validate(Drop with { DropTargetReps = [10, 0] })
                .ShouldOnlyFailWith("DropTargetReps[1]", Messages.ValidationPlannedSetsDropRepsZero);
        }
    }
}
