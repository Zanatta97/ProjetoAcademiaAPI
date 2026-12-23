using FluentAssertions;
using ProjetoAcademiaAPI.Application.Features.PersonalRecords;
using ProjetoAcademiaAPI.Domain.Entities;
using ProjetoAcademiaAPI.Domain.Enums;
using ProjetoAcademiaAPI.UnitTests.Helpers;

namespace ProjetoAcademiaAPI.UnitTests.Application.PersonalRecords
{
    public sealed class PersonalRecordCalculatorTests
    {
        private readonly WorkoutSession _session = SessionTestBuilder.NewSession();
        private readonly Dictionary<LoadKey, ExerciseBest> _history = [];

        private void AddHistory(decimal load, int reps, bool isPlate = false, long exerciseId = 1) =>
            _history[new LoadKey(exerciseId, isPlate)] = new ExerciseBest(exerciseId, load, reps);

        private bool[] Apply()
        {
            PersonalRecordCalculator.Apply(_session, _history);
            return [.. _session.Sets.Select(s => s.IsPersonalRecord)];
        }

        [Fact]
        public void Apply_ShouldNotMark_WhenExerciseHasNoHistory()
        {
            AddHistory(10, 1, exerciseId: 2);
            SessionTestBuilder.AddSetTo(_session, 100);

            Apply().Should().Equal(false);
        }

        [Theory]
        [InlineData(60, 8, false)]
        [InlineData(60, 9, true)]
        [InlineData(60.5, 1, true)]
        [InlineData(59.5, 30, false)]
        public void Apply_ShouldCompareLoadAndThenReps(double weight, int reps, bool expected)
        {
            AddHistory(60, 8);
            SessionTestBuilder.AddSetTo(_session, (decimal)weight, reps: reps);

            Apply().Should().Equal(expected);
        }

        [Fact]
        public void Apply_ShouldCompareEachSetWithTheBestSoFar()
        {
            AddHistory(60, 8);
            SessionTestBuilder.AddSetTo(_session, 62);
            SessionTestBuilder.AddSetTo(_session, 61);
            SessionTestBuilder.AddSetTo(_session, 62);
            SessionTestBuilder.AddSetTo(_session, 63);

            Apply().Should().Equal(true, false, false, true);
        }

        [Fact]
        public void Apply_ShouldCompareKgAndLbInKg()
        {
            AddHistory(45, 8);
            SessionTestBuilder.AddSetTo(_session, 99, WeightType.Lb);  // 44,91
            SessionTestBuilder.AddSetTo(_session, 100, WeightType.Lb); // 45,36
            SessionTestBuilder.AddSetTo(_session, 45.36m);

            Apply().Should().Equal(false, true, false);
        }

        [Fact]
        public void Apply_ShouldNotMark_WhenSameLbLoadIsRepeated()
        {
            AddHistory(20.41m, 8); // 45 lb como o banco guarda
            SessionTestBuilder.AddSetTo(_session, 45, WeightType.Lb);

            Apply().Should().Equal(false);
        }

        [Fact]
        public void Apply_ShouldComparePlatesOnlyWithPlates()
        {
            AddHistory(100, 8);
            AddHistory(10, 8, isPlate: true);
            SessionTestBuilder.AddSetTo(_session, 11, WeightType.Plate);
            SessionTestBuilder.AddSetTo(_session, 50);

            Apply().Should().Equal(true, false);
        }

        [Theory]
        [InlineData(SetType.WarmUp, false)]
        [InlineData(SetType.Feeder, false)]
        [InlineData(SetType.Working, true)]
        [InlineData(SetType.Drop, true)]
        public void Apply_ShouldConsiderOnlyWorkingAndDrop(SetType setType, bool expected)
        {
            AddHistory(60, 8);
            SessionTestBuilder.AddSetTo(_session, 100, setType: setType);

            Apply().Should().Equal(expected);
        }
    }
}
