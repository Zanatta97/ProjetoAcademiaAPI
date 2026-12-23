using FluentAssertions;
using ProjetoAcademiaAPI.Domain.Common;
using ProjetoAcademiaAPI.Domain.Entities;

namespace ProjetoAcademiaAPI.UnitTests.Domain
{
    public sealed class UserProfileTests
    {
        private readonly UserProfile _profile = new(Guid.NewGuid());

        private void Update(string? name = "Ana", int goal = 120, int rest = 60, string timeZone = "America/Sao_Paulo") =>
            _profile.Update(name, 170, goal, rest, timeZone);

        [Theory]
        [InlineData(null, null)]
        [InlineData("", null)]
        [InlineData("   ", null)]
        [InlineData("  Ana  ", "Ana")]
        public void Update_ShouldNormalizeName(string? name, string? expected)
        {
            Update(name: name);

            _profile.Name.Should().Be(expected);
        }

        [Fact]
        public void Update_ShouldMeasureNameAfterTrimming()
        {
            var name = new string('a', FieldLenghts.Name);

            Update(name: $" {name} ");

            _profile.Name.Should().Be(name);
        }

        [Fact]
        public void Update_ShouldThrow_WhenNameIsTooLong()
        {
            var act = () => Update(name: new string('a', FieldLenghts.Name + 1));

            act.Should().Throw<ArgumentException>().WithMessage($"{Messages.UserProfileNameTooLong}*");
        }

        [Fact]
        public void Update_ShouldThrow_WhenCardioGoalIsNegative()
        {
            var act = () => Update(goal: -1);

            act.Should().Throw<ArgumentException>()
                .WithMessage($"{Messages.WeeklyCardioGoalMinutesCannotBeNegative}*");
        }

        [Fact]
        public void Update_ShouldThrow_WhenRestTimeIsNegative()
        {
            var act = () => Update(rest: -1);

            act.Should().Throw<ArgumentException>()
                .WithMessage($"{Messages.DefaultRestTimeSecondsCannotBeNegative}*");
        }

        [Fact]
        public void Update_ShouldThrow_WhenTimeZoneIsBlank()
        {
            var act = () => Update(timeZone: " ");

            act.Should().Throw<ArgumentException>().WithMessage($"{Messages.TimeZoneCannotBeNullOrEmpty}*");
        }

        [Fact]
        public void Update_ShouldThrow_WhenTimeZoneIsUnknown()
        {
            var act = () => Update(timeZone: "Marte/Olympus");

            act.Should().Throw<ArgumentException>().WithMessage($"{Messages.InvalidTimeZone("Marte/Olympus")}*");
        }
    }
}
