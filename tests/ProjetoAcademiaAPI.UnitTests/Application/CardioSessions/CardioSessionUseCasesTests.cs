using FluentAssertions;
using FluentValidation;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using ProjetoAcademiaAPI.Application.Features.CardioSessions.Requests;
using ProjetoAcademiaAPI.Application.Features.CardioSessions.UseCases;
using ProjetoAcademiaAPI.Application.Features.CardioSessions.Validators;
using ProjetoAcademiaAPI.Application.Interfaces;
using ProjetoAcademiaAPI.Application.Interfaces.Repositories;
using ProjetoAcademiaAPI.Domain.Common;
using ProjetoAcademiaAPI.Domain.Entities;
using ProjetoAcademiaAPI.Domain.Exceptions;
using ProjetoAcademiaAPI.UnitTests.Helpers;

namespace ProjetoAcademiaAPI.UnitTests.Application.CardioSessions
{
    public sealed class CardioSessionUseCasesTests
    {
        private static readonly DateTimeOffset Start = new(2026, 1, 5, 10, 0, 0, TimeSpan.Zero);

        private readonly ICardioSessionRepository _repository = Substitute.For<ICardioSessionRepository>();
        private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
        private readonly ICurrentUser _currentUser = Substitute.For<ICurrentUser>();
        private readonly CreateCardioSessionRequest _request = new(Guid.NewGuid(), Start, Start.AddMinutes(30));
        private readonly CreateCardioSessionUseCase _create;

        public CardioSessionUseCasesTests()
        {
            _currentUser.UserId.Returns(Guid.NewGuid());
            _create = new(_repository, _unitOfWork, _currentUser, new CreateCardioSessionRequestValidator());
        }

        private CardioSession Saved(long id) =>
            new CardioSession(_currentUser.UserId, _request.ClientId, _request.StartedAt, _request.FinishedAt).WithId(id);

        [Fact]
        public async Task Create_ShouldSaveSessionForCurrentUser()
        {
            await _create.ExecuteAsync(_request, CancellationToken.None);

            _repository.Received(1).Add(Arg.Is<CardioSession>(s =>
                s.UserId == _currentUser.UserId && s.ClientId == _request.ClientId && s.DurationSeconds == 1800));
            await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Create_ShouldReturnExistingSession_WhenClientIdWasAlreadySent()
        {
            var saved = Saved(7);
            _repository.GetByClientIdAsync(_request.ClientId, Arg.Any<CancellationToken>()).Returns(saved);

            var response = await _create.ExecuteAsync(_request, CancellationToken.None);

            response.Id.Should().Be(7);
            _repository.DidNotReceive().Add(Arg.Any<CardioSession>());
            await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Create_ShouldReturnSavedSession_WhenConcurrentSendCausesConflict()
        {
            // Primeira busca: ainda não existe. Depois do conflito, o outro envio já gravou.
            var saved = Saved(9);
            _repository.GetByClientIdAsync(_request.ClientId, Arg.Any<CancellationToken>()).Returns(null, saved);
            _unitOfWork.SaveChangesAsync(Arg.Any<CancellationToken>()).ThrowsAsync(new ConflictException("Registro duplicado."));

            var response = await _create.ExecuteAsync(_request, CancellationToken.None);

            response.Id.Should().Be(9);
        }

        [Fact]
        public async Task Create_ShouldRethrowConflict_WhenSessionIsNotFoundAfterwards()
        {
            _unitOfWork.SaveChangesAsync(Arg.Any<CancellationToken>()).ThrowsAsync(new ConflictException("Registro duplicado."));

            var act = () => _create.ExecuteAsync(_request, CancellationToken.None);

            await act.Should().ThrowAsync<ConflictException>();
        }

        [Fact]
        public async Task Create_ShouldNotTouchRepository_WhenRequestIsInvalid()
        {
            var act = () => _create.ExecuteAsync(_request with { ClientId = Guid.Empty }, CancellationToken.None);

            await act.Should().ThrowAsync<ValidationException>();
            _repository.ReceivedCalls().Should().BeEmpty();
        }

        [Fact]
        public async Task Get_ShouldThrowNotFound_WhenSessionDoesNotExist()
        {
            var act = () => new GetCardioSessionUseCase(_repository).ExecuteAsync(1, CancellationToken.None);

            await act.Should().ThrowAsync<NotFoundException>().WithMessage(Messages.CardioSessionNotFound);
        }
    }
}
