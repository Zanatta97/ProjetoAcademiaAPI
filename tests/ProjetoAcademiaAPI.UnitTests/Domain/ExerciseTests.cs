using FluentAssertions;
using ProjetoAcademiaAPI.Domain.Common;
using ProjetoAcademiaAPI.Domain.Entities;
using ProjetoAcademiaAPI.Domain.Enums;
using ProjetoAcademiaAPI.Domain.Exceptions;

namespace ProjetoAcademiaAPI.UnitTests.Domain
{
    public sealed class ExerciseTests
    {
        private static Exercise Global() => new(null, "Supino Reto", MuscleGroup.Chest, null);
        private static Exercise Owned() => new(Guid.NewGuid(), "Rosca", MuscleGroup.Biceps, null);

        [Fact]
        public void IsGlobal_ShouldBeTrueOnlyWithoutOwner()
        {
            Global().IsGlobal.Should().BeTrue();
            Owned().IsGlobal.Should().BeFalse();
        }

        [Fact]
        public void Update_ShouldThrowAndKeepData_WhenExerciseIsGlobal()
        {
            var exercise = Global();

            var act = () => exercise.Update("Outro", MuscleGroup.Back, "x");

            act.Should().Throw<DomainException>().WithMessage(Messages.UpdateGlobalExerciseNotAllowed);
            exercise.Name.Should().Be("Supino Reto");
        }

        [Fact]
        public void Archive_ShouldThrow_WhenExerciseIsGlobal()
        {
            var exercise = Global();

            var act = () => exercise.Archive();

            act.Should().Throw<DomainException>().WithMessage(Messages.UpdateGlobalExerciseNotAllowed);
            exercise.IsArchived.Should().BeFalse();
        }

        [Fact]
        public void Update_ShouldChangeData_WhenExerciseBelongsToUser()
        {
            var exercise = Owned();

            exercise.Update("Rosca Martelo", MuscleGroup.Forearms, "Pegada neutra");

            exercise.Should().BeEquivalentTo(new
            {
                Name = "Rosca Martelo",
                MuscleGroup = MuscleGroup.Forearms,
                Observations = "Pegada neutra"
            });
        }

        [Fact]
        public void Archive_ShouldBeReversible_WhenExerciseBelongsToUser()
        {
            var exercise = Owned();

            exercise.Archive();
            exercise.IsArchived.Should().BeTrue();

            exercise.Unarchive();
            exercise.IsArchived.Should().BeFalse();
        }
    }
}
