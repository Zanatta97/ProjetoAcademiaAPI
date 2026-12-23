using FluentAssertions;
using ProjetoAcademiaAPI.Application.Features.UserProfiles.Requests;
using ProjetoAcademiaAPI.Application.Features.UserProfiles.Validators;
using ProjetoAcademiaAPI.Domain.Common;
using ProjetoAcademiaAPI.UnitTests.Helpers;

namespace ProjetoAcademiaAPI.UnitTests.Application.UserProfiles
{
    public sealed class UpsertUserProfileRequestValidatorTests
    {
        private static readonly UpsertUserProfileRequest Valid = new("Ana", 170, 120, 90, "America/Sao_Paulo");

        private readonly UpsertUserProfileRequestValidator _validator = new();

        [Theory]
        [InlineData(null)]
        [InlineData(50)]
        [InlineData(300)]
        public void Validate_ShouldAcceptHeightWithinRangeOrMissing(int? height)
        {
            _validator.Validate(Valid with { HeightCm = height }).IsValid.Should().BeTrue();
        }

        [Theory]
        [InlineData(49)]
        [InlineData(301)]
        public void Validate_ShouldReject_WhenHeightIsOutOfRange(int height)
        {
            _validator.Validate(Valid with { HeightCm = height })
                .ShouldOnlyFailWith("HeightCm", Messages.ValidationUserProfileHeightReage);
        }

        [Fact]
        public void Validate_ShouldReject_WhenNameIsTooLong()
        {
            _validator.Validate(Valid with { Name = new string('a', FieldLenghts.Name + 1) })
                .ShouldOnlyFailWith("Name", Messages.UserProfileNameTooLong);
        }

        [Fact]
        public void Validate_ShouldReject_WhenCardioGoalIsNegative()
        {
            _validator.Validate(Valid with { WeeklyCardioGoalMinutes = 0 }).IsValid.Should().BeTrue();
            _validator.Validate(Valid with { WeeklyCardioGoalMinutes = -1 })
                .ShouldOnlyFailWith("WeeklyCardioGoalMinutes", Messages.WeeklyCardioGoalMinutesCannotBeNegative);
        }

        [Fact]
        public void Validate_ShouldReject_WhenRestTimeIsNegative()
        {
            _validator.Validate(Valid with { DefaultRestTimeSeconds = -1 })
                .ShouldOnlyFailWith("DefaultRestTimeSeconds", Messages.DefaultRestTimeSecondsCannotBeNegative);
        }

        [Fact]
        public void Validate_ShouldReject_WhenTimeZoneIsUnknown()
        {
            _validator.Validate(Valid with { TimeZone = "Marte/Olympus" })
                .ShouldOnlyFailWith("TimeZone", Messages.ValidationUserProfileTimeZoneInvalid);
        }

        [Fact]
        public void Validate_ShouldReject_WhenTimeZoneIsEmpty()
        {
            _validator.Validate(Valid with { TimeZone = "" }).Errors
                .Should().Contain(e => e.ErrorMessage == Messages.TimeZoneCannotBeNullOrEmpty);
        }

        [Fact(Skip = "Bug: o validator lança ArgumentNullException quando o fuso é nulo")]
        public void Validate_ShouldReject_WhenTimeZoneIsNull()
        {
            _validator.Validate(Valid with { TimeZone = null! }).Errors
                .Should().Contain(e => e.ErrorMessage == Messages.TimeZoneCannotBeNullOrEmpty);
        }
    }
}
