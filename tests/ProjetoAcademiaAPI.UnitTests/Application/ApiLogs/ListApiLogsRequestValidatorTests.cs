using FluentAssertions;
using ProjetoAcademiaAPI.Application.Features.ApiLogs.Requests;
using ProjetoAcademiaAPI.Application.Features.ApiLogs.Validators;
using ProjetoAcademiaAPI.Domain.Common;
using ProjetoAcademiaAPI.Domain.Entities;
using ProjetoAcademiaAPI.UnitTests.Helpers;

namespace ProjetoAcademiaAPI.UnitTests.Application.ApiLogs
{
    public sealed class ListApiLogsRequestValidatorTests
    {
        private static readonly DateTimeOffset From = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);
        private static readonly ListApiLogsRequest Empty = new(null, null, null, null, null);

        private readonly ListApiLogsRequestValidator _validator = new();

        [Fact]
        public void Validate_ShouldAcceptRequestWithoutFilters()
        {
            _validator.Validate(Empty).IsValid.Should().BeTrue();
        }

        [Fact]
        public void Validate_ShouldAcceptOpenPeriods()
        {
            _validator.Validate(Empty with { From = From }).IsValid.Should().BeTrue();
            _validator.Validate(Empty with { To = From }).IsValid.Should().BeTrue();
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Validate_ShouldReject_WhenToIsNotAfterFrom(int minutes)
        {
            _validator.Validate(Empty with { From = From, To = From.AddMinutes(minutes) })
                .ShouldOnlyFailWith("To", Messages.ValidationApiLogToNotAfterFrom);
        }

        [Theory]
        [InlineData(99)]
        [InlineData(600)]
        public void Validate_ShouldReject_WhenStatusCodeIsOutOfRange(int statusCode)
        {
            _validator.Validate(Empty with { StatusCode = statusCode })
                .ShouldOnlyFailWith("StatusCode", Messages.ValidationApiLogStatusCodeInvalid);
        }

        [Fact]
        public void Validate_ShouldReject_WhenPathIsTooLong()
        {
            _validator.Validate(Empty with { Path = new string('a', ApiLog.MaxUrlLength + 1) })
                .ShouldOnlyFailWith("Path", Messages.ValidationApiLogPathTooLong.WithMaxLength(ApiLog.MaxUrlLength));
        }
    }
}
