using FluentAssertions;
using ProjetoAcademiaAPI.Application.Common;

namespace ProjetoAcademiaAPI.UnitTests.Application.Common
{
    public sealed class DateTimeConversionHelperTests
    {
        private static TimeZoneInfo Zone(string id) => TimeZoneInfo.FindSystemTimeZoneById(id);

        [Theory]
        [InlineData("2026-01-05", "2026-01-05")] // segunda
        [InlineData("2026-01-07", "2026-01-05")] // quarta
        [InlineData("2026-01-11", "2026-01-05")] // domingo fecha a semana
        [InlineData("2026-01-12", "2026-01-12")] // segunda seguinte
        [InlineData("2026-01-01", "2025-12-29")] // semana que atravessa o ano
        public void MondayOf_ShouldReturnMondayOfTheWeek(string date, string expected)
        {
            DateTimeConversionHelper.MondayOf(DateOnly.Parse(date)).Should().Be(DateOnly.Parse(expected));
        }

        [Theory]
        [InlineData("America/Sao_Paulo", "2026-01-06T02:59:59Z", "2026-01-05")]
        [InlineData("America/Sao_Paulo", "2026-01-06T03:00:00Z", "2026-01-06")]
        [InlineData("America/New_York", "2026-01-06T04:59:59Z", "2026-01-05")] // UTC-5 no inverno
        [InlineData("America/New_York", "2026-07-06T04:00:00Z", "2026-07-06")] // UTC-4 no verão
        public void ToLocalDate_ShouldUseUserTimeZone(string zone, string instant, string expected)
        {
            DateTimeConversionHelper.ToLocalDate(DateTimeOffset.Parse(instant), Zone(zone))
                .Should().Be(DateOnly.Parse(expected));
        }

        [Theory]
        [InlineData("America/Sao_Paulo", "2026-01-05", "2026-01-05T03:00:00Z")]
        [InlineData("America/New_York", "2026-03-08", "2026-03-08T05:00:00Z")] // dia em que o horário de verão começa
        [InlineData("America/New_York", "2026-03-09", "2026-03-09T04:00:00Z")]
        [InlineData("America/New_York", "2026-11-02", "2026-11-02T05:00:00Z")] // dia seguinte ao fim do horário de verão
        public void StartOfDayUtc_ShouldFollowDaylightSaving(string zone, string date, string expected)
        {
            var start = DateTimeConversionHelper.StartOfDayUtc(DateOnly.Parse(date), Zone(zone));

            start.Should().BeExactly(DateTimeOffset.Parse(expected));
        }

        [Fact]
        public void StartOfDayUtc_ShouldUseFirstExistingInstant_WhenMidnightWasSkipped()
        {
            // Em 04/11/2018 São Paulo pulou de 00:00 para 01:00: o dia começou às 01:00 (-02:00).
            var start = DateTimeConversionHelper.StartOfDayUtc(new DateOnly(2018, 11, 4), Zone("America/Sao_Paulo"));

            start.Should().BeExactly(DateTimeOffset.Parse("2018-11-04T03:00:00Z"));
        }
    }
}
