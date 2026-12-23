using FluentAssertions;
using FluentValidation;
using NSubstitute;
using ProjetoAcademiaAPI.Application.Features.WeightEntries.UseCases;
using ProjetoAcademiaAPI.Application.Features.WeightEntries.Validators;
using ProjetoAcademiaAPI.Application.Interfaces;
using ProjetoAcademiaAPI.Application.Interfaces.Repositories;
using ProjetoAcademiaAPI.Domain.Common;
using ProjetoAcademiaAPI.Domain.Entities;
using ProjetoAcademiaAPI.Domain.Exceptions;
using ProjetoAcademiaAPI.UnitTests.Helpers;

namespace ProjetoAcademiaAPI.UnitTests.Application.WeightEntries
{
    public sealed class WeightEntryUseCasesTests
    {
        private static readonly DateOnly Day = new(2026, 1, 5);

        private readonly IWeightEntryRepository _repository = Substitute.For<IWeightEntryRepository>();
        private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
        private readonly ICurrentUser _currentUser = Substitute.For<ICurrentUser>();
        private readonly CreateWeightEntryUseCase _create;

        public WeightEntryUseCasesTests()
        {
            _currentUser.UserId.Returns(Guid.NewGuid());
            _create = new(_repository, _unitOfWork, _currentUser, new CreateWeightEntryValidator());
        }

        private WeightEntry Existing(Guid ownerId)
        {
            var entry = new WeightEntry(ownerId, Day, 80m).WithId(3);
            _repository.GetByIdAsync(3, Arg.Any<CancellationToken>()).Returns(entry);
            return entry;
        }

        [Fact]
        public async Task Create_ShouldSaveEntryForCurrentUser()
        {
            WeightEntry? added = null;
            _repository.When(r => r.Add(Arg.Any<WeightEntry>())).Do(call => added = call.Arg<WeightEntry>());
            _repository.GetByIdAsync(Arg.Any<long>(), Arg.Any<CancellationToken>()).Returns(_ => added);

            var response = await _create.ExecuteAsync(new(Day, 80.5m), CancellationToken.None);

            response.Should().BeEquivalentTo(new { _currentUser.UserId, EntryDate = Day, Weight = 80.5m });
            await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Create_ShouldNotSave_WhenRequestIsInvalid()
        {
            var act = () => _create.ExecuteAsync(new(Day, 0m), CancellationToken.None);

            await act.Should().ThrowAsync<ValidationException>();
            _repository.ReceivedCalls().Should().BeEmpty();
        }

        [Fact]
        public async Task Get_ShouldThrowNotFound_WhenEntryBelongsToAnotherUser()
        {
            Existing(ownerId: Guid.NewGuid());

            var act = () => new GetWeightEntryUseCase(_repository, _currentUser).ExecuteAsync(3, CancellationToken.None);

            await act.Should().ThrowAsync<NotFoundException>().WithMessage(Messages.WeightEntryNotFound);
        }

        [Fact]
        public async Task Delete_ShouldRemoveAndSave()
        {
            var entry = Existing(_currentUser.UserId);

            await new DeleteWeightEntryUseCase(_repository, _unitOfWork).ExecuteAsync(3, CancellationToken.None);

            _repository.Received(1).Delete(entry);
            await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Delete_ShouldThrowNotFound_WhenEntryDoesNotExist()
        {
            var act = () => new DeleteWeightEntryUseCase(_repository, _unitOfWork).ExecuteAsync(1, CancellationToken.None);

            await act.Should().ThrowAsync<NotFoundException>().WithMessage(Messages.WeightEntryNotFound);
            await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
        }
    }
}
