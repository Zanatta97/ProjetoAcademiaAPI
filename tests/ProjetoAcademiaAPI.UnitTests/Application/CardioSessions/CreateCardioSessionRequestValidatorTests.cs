using FluentAssertions;
using ProjetoAcademiaAPI.Application.Features.CardioSessions.Requests;
using ProjetoAcademiaAPI.Application.Features.CardioSessions.Validators;
using ProjetoAcademiaAPI.Domain.Common;
using ProjetoAcademiaAPI.UnitTests.Helpers;

namespace ProjetoAcademiaAPI.UnitTests.Application.CardioSessions
{
    public sealed class CreateCardioSessionRequestValidatorTests
    {
        private static readonly DateTimeOffset Start = new(2026, 1, 5, 10, 0, 0, TimeSpan.Zero);
        private static readonly CreateCardioSessionRequest Valid = new(Guid.NewGuid(), Start, Start.AddMinutes(30));

        private readonly CreateCardioSessionRequestValidator _validator = new();

        [Fact]
        public void Validate_ShouldAcceptValidRequest()
        {
            _validator.Validate(Valid).IsValid.Should().BeTrue();
        }

        [Fact]
        public void Validate_ShouldReject_WhenClientIdIsEmpty()
        {
            _validator.Validate(Valid with { ClientId = Guid.Empty })
                .ShouldOnlyFailWith("ClientId", Messages.ValidationCardioSessionClientIdEmpty);
        }

        [Fact]
        public void Validate_ShouldReject_WhenStartedAtIsMissing()
        {
            _validator.Validate(Valid with { StartedAt = default })
                .ShouldOnlyFailWith("StartedAt", Messages.ValidationCardioSessionStartedAtEmpty);
        }

        [Fact]
        public void Validate_ShouldReject_WhenFinishedAtIsBeforeStartedAt()
        {
            _validator.Validate(Valid with { FinishedAt = Start.AddSeconds(-1) })
                .ShouldOnlyFailWith("FinishedAt", Messages.ValidationCardioSessionFinishedAtBeforeStartedAt);
        }

        [Fact]
        public void Validate_ShouldRejectMissingFinishedAt()
        {
            _validator.Validate(Valid with { FinishedAt = default }).Errors
                .Should().Contain(e => e.ErrorMessage == Messages.ValidationCardioSessionFinishedAtEmpty);
        }

        [Fact]
        public void Validate_ShouldReject_WhenFinishedAtIsInTheFuture()
        {
            _validator.Validate(Valid with { FinishedAt = DateTimeOffset.UtcNow.AddHours(1) })
                .ShouldOnlyFailWith("FinishedAt", Messages.ValidationCardioSessionFinishedAtFuture);
        }

        [Fact]
        public void Validate_ShouldReject_WhenStartedAtIsInTheFuture()
        {
            var future = DateTimeOffset.UtcNow.AddHours(1);

            _validator.Validate(Valid with { StartedAt = future, FinishedAt = future }).Errors
                .Should().Contain(e => e.PropertyName == "StartedAt"
                    && e.ErrorMessage == Messages.ValidationCardioSessionStartedAtFuture);
        }
    }
}
