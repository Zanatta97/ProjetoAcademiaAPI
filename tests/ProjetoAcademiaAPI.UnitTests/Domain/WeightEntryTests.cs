using FluentAssertions;
using ProjetoAcademiaAPI.Domain.Common;
using ProjetoAcademiaAPI.Domain.Entities;

namespace ProjetoAcademiaAPI.UnitTests.Domain
{
    public sealed class WeightEntryTests
    {
        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Constructor_ShouldThrow_WhenWeightIsNotPositive(int weight)
        {
            var act = () => new WeightEntry(Guid.NewGuid(), new DateOnly(2026, 1, 5), weight);

            act.Should().Throw<ArgumentException>().WithMessage(Messages.WeightMustBeGreaterThanZero);
        }
    }
}
