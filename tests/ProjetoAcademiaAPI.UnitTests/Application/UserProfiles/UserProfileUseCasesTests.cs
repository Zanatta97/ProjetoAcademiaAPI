using FluentAssertions;
using FluentValidation;
using NSubstitute;
using ProjetoAcademiaAPI.Application.Features.UserProfiles.Requests;
using ProjetoAcademiaAPI.Application.Features.UserProfiles.UseCases;
using ProjetoAcademiaAPI.Application.Features.UserProfiles.Validators;
using ProjetoAcademiaAPI.Application.Interfaces;
using ProjetoAcademiaAPI.Application.Interfaces.Repositories;
using ProjetoAcademiaAPI.Domain.Common;
using ProjetoAcademiaAPI.Domain.Entities;
using ProjetoAcademiaAPI.Domain.Exceptions;

namespace ProjetoAcademiaAPI.UnitTests.Application.UserProfiles
{
    public sealed class UserProfileUseCasesTests
    {
        private static readonly UpsertUserProfileRequest Request = new("Ana", 170, 120, 60, "America/New_York");

        private readonly Guid _userId = Guid.NewGuid();
        private readonly IUserProfileRepository _profiles = Substitute.For<IUserProfileRepository>();
        private readonly IWeightEntryRepository _weights = Substitute.For<IWeightEntryRepository>();
        private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
        private readonly ICurrentUser _currentUser = Substitute.For<ICurrentUser>();
        private readonly GetUserBMIUseCase _getBmi;
        private readonly UpsertUserProfileUseCase _upsert;

        public UserProfileUseCasesTests()
        {
            _currentUser.UserId.Returns(_userId);
            _getBmi = new(_currentUser, _profiles, _weights);
            _upsert = new(_profiles, _unitOfWork, _currentUser, new UpsertUserProfileRequestValidator());
        }

        private UserProfile ExistingProfile(int? heightCm)
        {
            var profile = new UserProfile(_userId);
            profile.Update("Antigo", heightCm, 0, 90, "America/Sao_Paulo");
            _profiles.GetByIdAsync(_userId, Arg.Any<CancellationToken>()).Returns(profile);
            _profiles.GetByIdReadOnlyAsync(_userId, Arg.Any<CancellationToken>()).Returns(profile);
            return profile;
        }

        private void LastWeight(decimal weight) =>
            _weights.GetLastWeightEntryAsync(Arg.Any<CancellationToken>())
                .Returns(new WeightEntry(_userId, new DateOnly(2026, 1, 5), weight));

        [Fact]
        public async Task GetProfile_ShouldReturnDefaultsWithoutSaving_WhenProfileDoesNotExist()
        {
            var response = await new GetUserProfileUseCase(_profiles, _currentUser).ExecuteAsync(CancellationToken.None);

            response.Should().BeEquivalentTo(new
            {
                UserId = _userId,
                Name = (string?)null,
                HeightCm = (int?)null,
                WeeklyCardioGoalMinutes = 0,
                DefaultRestTimeSeconds = 90,
                TimeZone = "America/Sao_Paulo"
            });
            _profiles.DidNotReceive().Add(Arg.Any<UserProfile>());
        }

        [Fact]
        public async Task Upsert_ShouldAddProfile_WhenItDoesNotExist()
        {
            UserProfile? added = null;
            _profiles.When(r => r.Add(Arg.Any<UserProfile>())).Do(call => added = call.Arg<UserProfile>());
            _profiles.GetByIdReadOnlyAsync(_userId, Arg.Any<CancellationToken>()).Returns(_ => added);

            var response = await _upsert.ExecuteAsync(Request, CancellationToken.None);

            response.Should().BeEquivalentTo(new { UserId = _userId, Name = "Ana", HeightCm = 170, TimeZone = "America/New_York" });
            await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Upsert_ShouldUpdateTrackedProfile_WhenItExists()
        {
            var profile = ExistingProfile(160);

            await _upsert.ExecuteAsync(Request, CancellationToken.None);

            profile.HeightCm.Should().Be(170);
            _profiles.DidNotReceive().Add(Arg.Any<UserProfile>());
        }

        [Fact]
        public async Task Upsert_ShouldNotSave_WhenRequestIsInvalid()
        {
            var act = () => _upsert.ExecuteAsync(Request with { HeightCm = 10 }, CancellationToken.None);

            await act.Should().ThrowAsync<ValidationException>();
            await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task GetBmi_ShouldDivideWeightBySquaredHeightInMeters()
        {
            ExistingProfile(175);
            LastWeight(80m);

            var response = await _getBmi.ExecuteAsync(CancellationToken.None);

            // 80 / 1,75² = 26,1224...
            response.BMI.Should().Be(26.12m);
            response.LastWeightKg.Should().Be(80m);
            response.LastWeightDate.Should().Be(new DateOnly(2026, 1, 5));
        }

        [Fact]
        public async Task GetBmi_ShouldThrowNotFound_WhenProfileDoesNotExist()
        {
            var act = () => _getBmi.ExecuteAsync(CancellationToken.None);

            await act.Should().ThrowAsync<NotFoundException>().WithMessage(Messages.UserProfileNotFound);
        }

        [Fact]
        public async Task GetBmi_ShouldThrowNotFound_WhenThereIsNoWeight()
        {
            ExistingProfile(175);

            var act = () => _getBmi.ExecuteAsync(CancellationToken.None);

            await act.Should().ThrowAsync<NotFoundException>().WithMessage(Messages.NoWeightEntriesFound);
        }

        [Fact]
        public async Task GetBmi_ShouldThrowDomainException_WhenHeightIsNotSet()
        {
            ExistingProfile(null);
            LastWeight(80m);

            var act = () => _getBmi.ExecuteAsync(CancellationToken.None);

            await act.Should().ThrowExactlyAsync<DomainException>().WithMessage(Messages.UserHeightNotSet);
        }
    }
}
