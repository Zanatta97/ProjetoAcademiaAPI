using FluentAssertions;
using ProjetoAcademiaAPI.Domain.Common;
using ProjetoAcademiaAPI.Domain.Entities;
using ProjetoAcademiaAPI.Domain.Enums;
using ProjetoAcademiaAPI.UnitTests.Helpers;

namespace ProjetoAcademiaAPI.UnitTests.Domain
{
    public sealed class WorkoutTests
    {
        private readonly Workout _workout = WorkoutTestBuilder.NewWorkout();

        [Fact]
        public void AddExercise_ShouldNumberExercisesInInsertionOrder()
        {
            WorkoutTestBuilder.AddExerciseTo(_workout, 30);
            WorkoutTestBuilder.AddExerciseTo(_workout, 10);
            WorkoutTestBuilder.AddExerciseTo(_workout, 20);

            _workout.Exercises.Select(e => (e.ExerciseId, e.Order)).Should().Equal((30, 1), (10, 2), (20, 3));
        }

        [Fact]
        public void AddExercise_ShouldCopyOwnerFromWorkout()
        {
            var item = WorkoutTestBuilder.AddExerciseTo(_workout, 1);
            item.AddPlannedSet(3, SetType.Working, 10, null, null);

            // O filtro global por usuário lê o UserId de cada filho, não só o da ficha.
            item.UserId.Should().Be(_workout.UserId);
            item.PlannedSets.Single().UserId.Should().Be(_workout.UserId);
        }

        [Fact]
        public void AddExercise_ShouldThrow_WhenRestIsNegative()
        {
            var act = () => WorkoutTestBuilder.AddExerciseTo(_workout, 1, restSeconds: -1);

            act.Should().Throw<ArgumentException>().WithMessage(Messages.RestTimeSecondsCannotBeNegative);
            _workout.Exercises.Should().BeEmpty();
        }

        [Fact]
        public void ClearExercises_ShouldRestartOrder_WhenExercisesAreReplaced()
        {
            WorkoutTestBuilder.AddExerciseTo(_workout, 1);
            WorkoutTestBuilder.AddExerciseTo(_workout, 2);

            _workout.ClearExercises();
            WorkoutTestBuilder.AddExerciseTo(_workout, 3);

            _workout.Exercises.Select(e => (e.ExerciseId, e.Order)).Should().Equal((3, 1));
        }

        [Fact]
        public void Update_ShouldChangeDataAndKeepExercises()
        {
            WorkoutTestBuilder.AddExerciseTo(_workout, 1);

            _workout.Update("Treino B", DaysOfWeek.Tuesday | DaysOfWeek.Friday, "Leve");

            _workout.Name.Should().Be("Treino B");
            _workout.DaysOfWeek.Should().Be(DaysOfWeek.Tuesday | DaysOfWeek.Friday);
            _workout.Observations.Should().Be("Leve");
            _workout.Exercises.Should().ContainSingle();
        }

        [Fact]
        public void Archive_ShouldBeReversible()
        {
            _workout.Archive();
            _workout.IsArchived.Should().BeTrue();

            _workout.Unarchive();
            _workout.IsArchived.Should().BeFalse();
        }
    }
}
