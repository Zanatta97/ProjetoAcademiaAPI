using FluentAssertions;
using ProjetoAcademiaAPI.Domain.Common;
using ProjetoAcademiaAPI.Domain.Entities;
using ProjetoAcademiaAPI.Domain.Enums;
using ProjetoAcademiaAPI.Domain.Exceptions;
using ProjetoAcademiaAPI.UnitTests.Helpers;

namespace ProjetoAcademiaAPI.UnitTests.Domain
{
    public sealed class WorkoutSessionTests
    {
        [Fact]
        public void Register_ShouldCalculateDurationAcrossOffsets()
        {
            var start = new DateTimeOffset(2026, 1, 5, 10, 0, 0, TimeSpan.FromHours(-3));
            var finish = new DateTimeOffset(2026, 1, 5, 14, 0, 30, TimeSpan.Zero);

            var session = WorkoutSession.Register(
                Guid.NewGuid(), Guid.NewGuid(), 1, start, finish, null);

            session.DurationSeconds.Should().Be(3630);
            session.TotalVolumeKg.Should().Be(0);
        }

        [Fact]
        public void Register_ShouldThrow_WhenItEndsBeforeStarting()
        {
            var act = () => SessionTestBuilder.NewSession(minutes: -1);

            act.Should().Throw<DomainException>().WithMessage(Messages.StartTimeCannotBeAfterEndTime);
        }

        [Fact]
        public void AddSet_ShouldSumOnlyWorkingAndDropInKg()
        {
            var session = SessionTestBuilder.NewSession();

            SessionTestBuilder.AddSetTo(session, 100, reps: 10, setType: SetType.WarmUp);
            SessionTestBuilder.AddSetTo(session, 100, reps: 10, setType: SetType.Feeder);
            SessionTestBuilder.AddSetTo(session, 60.5m, reps: 8);                                // 484
            SessionTestBuilder.AddSetTo(session, 45, WeightType.Lb, 10, SetType.Drop);           // 204,10
            SessionTestBuilder.AddSetTo(session, 12, WeightType.Plate, 10);                      // 600

            session.TotalVolumeKg.Should().Be(1288.10m);
        }

        [Fact]
        public void AddSet_ShouldNumberSetsAndCopyOwner()
        {
            var session = SessionTestBuilder.NewSession();

            SessionTestBuilder.AddSetTo(session, 60, exerciseId: 9);
            SessionTestBuilder.AddSetTo(session, 60, exerciseId: 3, observations: "Leve");

            session.Sets.Select(s => (s.Order, s.ExerciseId, s.Observations)).Should().Equal((1, 9, null), (2, 3, "Leve"));
            // O filtro global por usuário lê o UserId de cada série, não só o da sessão.
            session.Sets.Should().OnlyContain(s => s.UserId == session.UserId);
        }

        [Fact]
        public void SessionSet_ShouldKeepTypedWeightAndExposeComparableLoad()
        {
            var kg = SessionTestBuilder.NewSet(45);
            var lb = SessionTestBuilder.NewSet(45, WeightType.Lb);
            var plate = SessionTestBuilder.NewSet(45, WeightType.Plate);

            new[] { kg, lb, plate }.Select(s => (s.Weight, s.WeightType, s.WeightKg, s.ComparableLoad)).Should().Equal(
                (45, WeightType.Kg, 45, 45),
                (45, WeightType.Lb, 20.41m, 20.41m),
                (45, WeightType.Plate, null, 45));
        }
    }
}
