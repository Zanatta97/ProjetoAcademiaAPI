using FluentAssertions;
using ProjetoAcademiaAPI.Domain.Entities;

namespace ProjetoAcademiaAPI.UnitTests.Domain
{
    public sealed class CardioSessionTests
    {
        [Fact]
        public void Constructor_ShouldCalculateDuration_EvenWhenOffsetsDiffer()
        {
            var start = new DateTimeOffset(2026, 1, 5, 7, 0, 0, TimeSpan.FromHours(-3));
            var end = new DateTimeOffset(2026, 1, 5, 10, 30, 15, TimeSpan.Zero);

            var session = new CardioSession(Guid.NewGuid(), Guid.NewGuid(), start, end);

            session.DurationSeconds.Should().Be(30 * 60 + 15);
        }
    }
}
