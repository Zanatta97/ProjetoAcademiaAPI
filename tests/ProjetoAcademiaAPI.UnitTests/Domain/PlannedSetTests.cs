using FluentAssertions;
using ProjetoAcademiaAPI.Domain.Common;
using ProjetoAcademiaAPI.Domain.Entities;
using ProjetoAcademiaAPI.Domain.Enums;
using ProjetoAcademiaAPI.Domain.Exceptions;
using ProjetoAcademiaAPI.UnitTests.Helpers;

namespace ProjetoAcademiaAPI.UnitTests.Domain
{
    // O construtor de PlannedSet é interno: a série nasce sempre por WorkoutExercise.AddPlannedSet.
    public sealed class PlannedSetTests
    {
        private readonly WorkoutExercise _item =
            WorkoutTestBuilder.AddExerciseTo(WorkoutTestBuilder.NewWorkout(), exerciseId: 1);

        [Fact]
        public void AddPlannedSet_ShouldNumberSetsInInsertionOrder()
        {
            _item.AddPlannedSet(1, SetType.WarmUp, 15, null, null);
            _item.AddPlannedSet(1, SetType.Feeder, 6, null, null);
            _item.AddPlannedSet(3, SetType.Working, 8, null, null);

            _item.PlannedSets.Select(s => (s.SetType, s.Order))
                .Should().Equal((SetType.WarmUp, 1), (SetType.Feeder, 2), (SetType.Working, 3));
        }

        [Theory]
        [InlineData(null, false)]
        [InlineData(12, true)]
        public void IsRange_ShouldDependOnMaxReps(int? targetRepsMax, bool expected)
        {
            _item.AddPlannedSet(3, SetType.Working, 8, targetRepsMax, null);

            _item.PlannedSets.Single().IsRange.Should().Be(expected);
        }

        [Fact]
        public void AddPlannedSet_ShouldThrow_WhenMaxRepsIsLessThanMinReps()
        {
            var act = () => _item.AddPlannedSet(3, SetType.Working, 10, 8, null);

            act.Should().Throw<DomainException>().WithMessage(Messages.MaxRepsCannotBeLessThanMinReps);
        }

        public static TheoryData<int[]?> InvalidDrops => new() { null, Array.Empty<int>(), new[] { 10 } };

        [Theory]
        [MemberData(nameof(InvalidDrops))]
        public void AddPlannedSet_ShouldThrow_WhenDropSetHasLessThanTwoDrops(int[]? drops)
        {
            var act = () => _item.AddPlannedSet(1, SetType.Drop, 10, null, drops);

            act.Should().Throw<DomainException>().WithMessage(Messages.DropSetRequiresDropTargetReps);
        }

        [Fact]
        public void AddPlannedSet_ShouldKeepDrops_WhenDropSetIsValid()
        {
            _item.AddPlannedSet(1, SetType.Drop, 10, null, [10, 8, 6]);

            _item.PlannedSets.Single().DropTargetReps.Should().Equal(10, 8, 6);
        }

        [Fact]
        public void AddPlannedSet_ShouldUseEmptyDrops_WhenSetIsNotDropAndDropsAreNull()
        {
            _item.AddPlannedSet(3, SetType.Working, 10, null, null);

            _item.PlannedSets.Single().DropTargetReps.Should().BeEmpty();
        }

        [Theory]
        [InlineData(SetType.WarmUp, false)]
        [InlineData(SetType.Feeder, false)]
        [InlineData(SetType.Working, true)]
        [InlineData(SetType.Drop, true)]
        public void CountAsVolume_ShouldOnlyIncludeWorkingAndDrop(SetType setType, bool expected)
        {
            setType.CountAsVolume().Should().Be(expected);
        }
    }
}
