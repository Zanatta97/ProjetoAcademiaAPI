using FluentAssertions;
using ProjetoAcademiaAPI.Application.Features.Dashboard;
using ProjetoAcademiaAPI.Application.Features.Dashboard.Responses;
using ProjetoAcademiaAPI.Domain.Entities;
using ProjetoAcademiaAPI.Domain.Enums;
using ProjetoAcademiaAPI.UnitTests.Helpers;

namespace ProjetoAcademiaAPI.UnitTests.Application.Dashboard
{
    public sealed class ExerciseProgressBuilderTests
    {
        private static readonly TimeZoneInfo SaoPaulo = TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");
        private static readonly DateOnly Monday = new(2026, 1, 5);

        private static IReadOnlyList<ExerciseProgressResponse> Build(params SessionSet[] sets) =>
            ExerciseProgressBuilder.BuildProgress(sets, SaoPaulo);

        [Fact]
        public void BuildProgress_ShouldReturnEmpty_WhenThereAreNoSets()
        {
            Build().Should().BeEmpty();
        }

        [Fact]
        public void BuildProgress_ShouldKeepHeaviestSetOfTheDay_ComparingKgAndLb()
        {
            var point = Build(SessionTestBuilder.NewSet(60, reps: 12), SessionTestBuilder.NewSet(140, WeightType.Lb, 6))
                .Should().ContainSingle().Subject;

            point.Should().Be(new ExerciseProgressResponse(Monday, 6, 140, WeightType.Lb, 63.50m));
        }

        [Fact]
        public void BuildProgress_ShouldPreferMoreReps_WhenLoadIsTheSame()
        {
            Build(SessionTestBuilder.NewSet(60, reps: 8), SessionTestBuilder.NewSet(60, reps: 10), SessionTestBuilder.NewSet(60, reps: 9))
                .Should().ContainSingle().Which.Reps.Should().Be(10);
        }

        [Fact]
        public void BuildProgress_ShouldKeepPlatesInTheirOwnPoint_PreferringMorePlates()
        {
            var points = Build(
                SessionTestBuilder.NewSet(60),
                SessionTestBuilder.NewSet(8, WeightType.Plate, 15),
                SessionTestBuilder.NewSet(10, WeightType.Plate, 5));

            points.Should().BeEquivalentTo(
            [
                new ExerciseProgressResponse(Monday, 8, 60, WeightType.Kg, 60),
                new ExerciseProgressResponse(Monday, 5, 10, WeightType.Plate, null)
            ]);
        }

        [Fact]
        public void BuildProgress_ShouldUseLocalDayInChronologicalOrder()
        {
            // 1h de terça em UTC ainda é segunda à noite em São Paulo.
            var points = Build(
                SessionTestBuilder.NewSet(62, completedAt: new DateTimeOffset(2026, 1, 6, 12, 0, 0, TimeSpan.Zero)),
                SessionTestBuilder.NewSet(61, completedAt: new DateTimeOffset(2026, 1, 6, 1, 0, 0, TimeSpan.Zero)));

            points.Select(p => (p.RecordedDate, p.Weight)).Should().Equal((Monday, 61), (Monday.AddDays(1), 62));
        }
    }
}
