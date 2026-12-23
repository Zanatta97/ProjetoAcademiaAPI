using FluentAssertions;
using ProjetoAcademiaAPI.Application.Features.WorkoutSessions.Requests;
using ProjetoAcademiaAPI.Application.Features.WorkoutSessions.Validators;
using ProjetoAcademiaAPI.Domain.Common;
using ProjetoAcademiaAPI.Domain.Enums;
using ProjetoAcademiaAPI.UnitTests.Helpers;

namespace ProjetoAcademiaAPI.UnitTests.Application.WorkoutSessions
{
    public sealed class SessionSetRequestValidatorTests
    {
        private static readonly SessionSetRequest Valid = SessionTestBuilder.NewSetRequest();

        private readonly SessionSetRequestValidator _validator = new();

        [Theory]
        [InlineData(WeightType.Kg)]
        [InlineData(WeightType.Lb)]
        [InlineData(WeightType.Plate)]
        public void Validate_ShouldAcceptEveryWeightType(WeightType weightType)
        {
            _validator.Validate(Valid with { WeightType = weightType }).IsValid.Should().BeTrue();
        }

        [Fact]
        public void Validate_ShouldAcceptBodyweightAndLongestObservations()
        {
            _validator.Validate(Valid with { Weight = 0, Observations = new string('a', FieldLenghts.Observations) })
                .IsValid.Should().BeTrue();
        }

        [Fact]
        public void Validate_ShouldReject_WhenExerciseIsMissing()
        {
            _validator.Validate(Valid with { ExerciseId = 0 })
                .ShouldOnlyFailWith("ExerciseId", Messages.ValidationSessionSetExerciseIdEmpty);
        }

        [Fact]
        public void Validate_ShouldReject_WhenPlannedSetIsZero()
        {
            _validator.Validate(Valid with { PlannedSetId = 0 })
                .ShouldOnlyFailWith("PlannedSetId", Messages.ValidationSessionSetPlannedSetIdInvalid);
        }

        [Fact]
        public void Validate_ShouldReject_WhenSetTypeIsUnknown()
        {
            _validator.Validate(Valid with { SetType = (SetType)99 })
                .ShouldOnlyFailWith("SetType", Messages.ValidationPlannedSetTypeInvalid);
        }

        [Fact]
        public void Validate_ShouldReject_WhenWeightIsMissingOrNegative()
        {
            _validator.Validate(Valid with { Weight = null })
                .ShouldOnlyFailWith("Weight", Messages.ValidationSessionSetWeightEmpty);
            _validator.Validate(Valid with { Weight = -0.01m })
                .ShouldOnlyFailWith("Weight", Messages.ValidationSessionSetWeightNegative);
        }

        [Theory]
        [InlineData(WeightType.Kg)]
        [InlineData(WeightType.Lb)]
        [InlineData(WeightType.Plate)]
        public void Validate_ShouldLimitWeightToTheColumn_ForEveryWeightType(WeightType weightType)
        {
            _validator.Validate(Valid with { Weight = 9999.99m, WeightType = weightType }).IsValid.Should().BeTrue();
            _validator.Validate(Valid with { Weight = 10_000m, WeightType = weightType })
                .ShouldOnlyFailWith("Weight", Messages.ValidationSessionSetWeightTooHigh);
        }

        [Fact]
        public void Validate_ShouldAcceptAtMostTwoDecimals_IgnoringTrailingZeros()
        {
            _validator.Validate(Valid with { Weight = 20.25m }).IsValid.Should().BeTrue();
            _validator.Validate(Valid with { Weight = 20.000m }).IsValid.Should().BeTrue();
            _validator.Validate(Valid with { Weight = 20.004m })
                .ShouldOnlyFailWith("Weight", Messages.ValidationSessionSetWeightDecimals);
        }

        [Theory]
        [InlineData(null)]
        [InlineData((WeightType)99)]
        public void Validate_ShouldReject_WhenWeightTypeIsMissingOrUnknown(WeightType? weightType)
        {
            _validator.Validate(Valid with { WeightType = weightType })
                .ShouldOnlyFailWith("WeightType", Messages.ValidationSessionSetWeightTypeInvalid);
        }

        [Fact]
        public void Validate_ShouldReject_WhenRepsIsZero()
        {
            _validator.Validate(Valid with { Reps = 0 })
                .ShouldOnlyFailWith("Reps", Messages.ValidationSessionSetRepsZero);
        }

        [Fact]
        public void Validate_ShouldReject_WhenCompletedAtIsMissing()
        {
            _validator.Validate(Valid with { CompletedAt = default })
                .ShouldOnlyFailWith("CompletedAt", Messages.ValidationSessionSetCompletedAtEmpty);
        }

        [Fact]
        public void Validate_ShouldReject_WhenObservationsAreTooLong()
        {
            _validator.Validate(Valid with { Observations = new string('a', FieldLenghts.Observations + 1) })
                .ShouldOnlyFailWith("Observations",
                    Messages.ValidationObservationsTooLong.WithMaxLength(FieldLenghts.Observations));
        }
    }

    public sealed class CreateWorkoutSessionRequestValidatorTests
    {
        private static readonly CreateWorkoutSessionRequest Valid =
            SessionTestBuilder.NewSessionRequest(SessionTestBuilder.NewSetRequest());

        private readonly CreateWorkoutSessionRequestValidator _validator = new();

        [Fact]
        public void Validate_ShouldAcceptSetsOnTheEdgesOfTheSession()
        {
            var request = Valid with
            {
                Observations = new string('a', FieldLenghts.Observations),
                Sets =
                [
                    SessionTestBuilder.NewSetRequest(completedAt: Valid.StartedAt),
                    SessionTestBuilder.NewSetRequest(completedAt: Valid.FinishedAt)
                ]
            };

            _validator.Validate(request).IsValid.Should().BeTrue();
        }

        [Fact]
        public void Validate_ShouldReject_WhenIdsAreMissing()
        {
            _validator.Validate(Valid with { ClientId = Guid.Empty })
                .ShouldOnlyFailWith("ClientId", Messages.ValidationWorkoutSessionClientIdEmpty);
            _validator.Validate(Valid with { WorkoutId = 0 })
                .ShouldOnlyFailWith("WorkoutId", Messages.ValidationWorkoutSessionWorkoutIdEmpty);
        }

        [Fact]
        public void Validate_ShouldReject_WhenDatesAreMissing()
        {
            // As outras regras de data também falham aqui: importa que a de obrigatoriedade esteja entre elas.
            _validator.Validate(Valid with { StartedAt = default }).Errors.Select(e => e.ErrorMessage)
                .Should().Contain(Messages.ValidationWorkoutSessionStartedAtEmpty);
            _validator.Validate(Valid with { FinishedAt = default }).Errors.Select(e => e.ErrorMessage)
                .Should().Contain(Messages.ValidationWorkoutSessionFinishedAtEmpty);
        }

        [Fact]
        public void Validate_ShouldReject_WhenItDoesNotEndAfterStarting()
        {
            var request = Valid with
            {
                FinishedAt = Valid.StartedAt,
                Sets = [SessionTestBuilder.NewSetRequest(completedAt: Valid.StartedAt)]
            };

            _validator.Validate(request)
                .ShouldOnlyFailWith("FinishedAt", Messages.ValidationWorkoutSessionFinishedAtBeforeStartedAt);
        }

        [Fact]
        public void Validate_ShouldTolerateSmallClockDifference()
        {
            var now = DateTimeOffset.UtcNow;
            CreateWorkoutSessionRequest EndingAt(DateTimeOffset finish) =>
                Valid with { StartedAt = now.AddHours(-1), FinishedAt = finish, Sets = [SessionTestBuilder.NewSetRequest(completedAt: now)] };

            _validator.Validate(EndingAt(now.AddMinutes(3))).IsValid.Should().BeTrue();
            _validator.Validate(EndingAt(now.AddMinutes(30)))
                .ShouldOnlyFailWith("FinishedAt", Messages.ValidationWorkoutSessionFinishedAtFuture);
        }

        [Fact]
        public void Validate_ShouldReject_WhenItStartsInTheFuture()
        {
            var start = DateTimeOffset.UtcNow.AddHours(1);

            _validator.Validate(Valid with { StartedAt = start, FinishedAt = start.AddHours(1) }).Errors
                .Should().Contain(e => e.PropertyName == "StartedAt" && e.ErrorMessage == Messages.ValidationWorkoutSessionStartedAtFuture);
        }

        [Fact]
        public void Validate_ShouldReject_WhenObservationsAreTooLong()
        {
            _validator.Validate(Valid with { Observations = new string('a', FieldLenghts.Observations + 1) })
                .ShouldOnlyFailWith("Observations",
                    Messages.ValidationObservationsTooLong.WithMaxLength(FieldLenghts.Observations));
        }

        [Fact]
        public void Validate_ShouldReject_WhenThereAreNoSets()
        {
            _validator.Validate(Valid with { Sets = [] })
                .ShouldOnlyFailWith("Sets", Messages.ValidationWorkoutSessionSetsEmpty);
        }

        [Fact]
        public void Validate_ShouldReject_WhenSetIsNull()
        {
            _validator.Validate(Valid with { Sets = [SessionTestBuilder.NewSetRequest(), null!] })
                .ShouldOnlyFailWith("Sets[1]", Messages.ValidationSessionSetNull);
        }

        [Fact]
        public void Validate_ShouldReject_WhenSetsIsNull()
        {
            _validator.Validate(Valid with { Sets = null! })
                .ShouldOnlyFailWith("Sets", Messages.ValidationWorkoutSessionSetsEmpty);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(61)]
        public void Validate_ShouldReject_WhenSetIsOutsideTheSession(int minute)
        {
            var outside = SessionTestBuilder.NewSetRequest(completedAt: Valid.StartedAt.AddMinutes(minute));

            _validator.Validate(Valid with { Sets = [SessionTestBuilder.NewSetRequest(), outside] })
                .ShouldOnlyFailWith("Sets[1]", Messages.ValidationSessionSetCompletedAtOutsideSession);
        }

        [Fact]
        public void Validate_ShouldPointToTheInvalidSet()
        {
            _validator.Validate(Valid with { Sets = [SessionTestBuilder.NewSetRequest(), SessionTestBuilder.NewSetRequest(weight: null)] })
                .ShouldOnlyFailWith("Sets[1].Weight", Messages.ValidationSessionSetWeightEmpty);
        }
    }
}
