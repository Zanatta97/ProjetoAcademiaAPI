using FluentAssertions;
using FluentValidation;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using ProjetoAcademiaAPI.Application.Common;
using ProjetoAcademiaAPI.Application.Features.PersonalRecords;
using ProjetoAcademiaAPI.Application.Features.WorkoutSessions.Mappings;
using ProjetoAcademiaAPI.Application.Features.WorkoutSessions.Requests;
using ProjetoAcademiaAPI.Application.Features.WorkoutSessions.UseCases;
using ProjetoAcademiaAPI.Application.Features.WorkoutSessions.Validators;
using ProjetoAcademiaAPI.Application.Interfaces;
using ProjetoAcademiaAPI.Application.Interfaces.Repositories;
using ProjetoAcademiaAPI.Domain.Common;
using ProjetoAcademiaAPI.Domain.Entities;
using ProjetoAcademiaAPI.Domain.Enums;
using ProjetoAcademiaAPI.Domain.Exceptions;
using ProjetoAcademiaAPI.UnitTests.Helpers;

namespace ProjetoAcademiaAPI.UnitTests.Application.WorkoutSessions
{
    public sealed class WorkoutSessionUseCasesTests
    {
        private readonly IWorkoutSessionRepository _sessions = Substitute.For<IWorkoutSessionRepository>();
        private readonly IWorkoutRepository _workouts = Substitute.For<IWorkoutRepository>();
        private readonly IExerciseRepository _exercises = Substitute.For<IExerciseRepository>();
        private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
        private readonly ICurrentUser _currentUser = Substitute.For<ICurrentUser>();
        private readonly CreateWorkoutSessionRequest _request =
            SessionTestBuilder.NewSessionRequest(SessionTestBuilder.NewSetRequest());
        private readonly CreateWorkoutSessionUseCase _create;

        public WorkoutSessionUseCasesTests()
        {
            _currentUser.UserId.Returns(Guid.NewGuid());
            _workouts.ExistsAsync(_request.WorkoutId, Arg.Any<CancellationToken>()).Returns(true);
            _exercises.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(new Exercise(null, "Supino", MuscleGroup.Chest, null));
            SaveHistory([]);
            _create = new(_sessions, _workouts, _exercises, _unitOfWork, _currentUser, new CreateWorkoutSessionRequestValidator());
        }

        private void SaveHistory(Dictionary<LoadKey, ExerciseBest> history) =>
            _sessions.GetBestSetsAsync(Arg.Any<IEnumerable<long>>(), Arg.Any<CancellationToken>()).Returns(history);

        private WorkoutSession Saved(long id) =>
            SessionTestBuilder.NewSession(userId: _currentUser.UserId, clientId: _request.ClientId).WithId(id);

        [Fact]
        public async Task Create_ShouldSaveSessionForCurrentUser()
        {
            var response = await _create.ExecuteAsync(_request, CancellationToken.None);

            response.TotalVolumeKg.Should().Be(480);
            _sessions.Received(1).Add(Arg.Is<WorkoutSession>(s =>
                s.UserId == _currentUser.UserId && s.ClientId == _request.ClientId && s.DurationSeconds == 3600 && s.Sets.Count == 1));
            await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Create_ShouldOrderSetsByCompletionBeforeLookingForRecords()
        {
            SaveHistory(new() { [new LoadKey(1, false)] = new ExerciseBest(1, 60, 8) });
            var request = _request with
            {
                Sets =
                [
                    SessionTestBuilder.NewSetRequest(65, completedAt: SessionTestBuilder.Start.AddMinutes(20)),
                    SessionTestBuilder.NewSetRequest(62, completedAt: SessionTestBuilder.Start.AddMinutes(10))
                ]
            };

            var response = await _create.ExecuteAsync(request, CancellationToken.None);

            // Na ordem do corpo, 65 viria primeiro e 62 não seria recorde.
            response.Sets.Select(s => (s.Order, s.Weight, s.IsPersonalRecord)).Should().Equal((1, 62, true), (2, 65, true));
        }

        [Fact]
        public async Task Create_ShouldReturnExistingSession_WhenClientIdWasAlreadySent()
        {
            var saved = Saved(7);
            _sessions.GetByClientIdAsync(_request.ClientId, Arg.Any<CancellationToken>()).Returns(saved);

            var response = await _create.ExecuteAsync(_request, CancellationToken.None);

            response.Id.Should().Be(7);
            await _workouts.DidNotReceiveWithAnyArgs().ExistsAsync(default, default);
            _sessions.DidNotReceive().Add(Arg.Any<WorkoutSession>());
            await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Create_ShouldReturnSavedSession_WhenConcurrentSendCausesConflict()
        {
            // Primeira busca: ainda não existe. Depois do conflito, o outro envio já gravou.
            var saved = Saved(9);
            _sessions.GetByClientIdAsync(_request.ClientId, Arg.Any<CancellationToken>()).Returns(null, saved);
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
        public async Task Create_ShouldNotSave_WhenWorkoutDoesNotExist()
        {
            var act = () => _create.ExecuteAsync(_request with { WorkoutId = 99 }, CancellationToken.None);

            await act.Should().ThrowAsync<NotFoundException>().WithMessage(Messages.WorkoutNotFound);
            _sessions.DidNotReceive().Add(Arg.Any<WorkoutSession>());
            await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Create_ShouldNotSave_WhenAnyExerciseDoesNotExist()
        {
            var request = _request with { Sets = [.. _request.Sets, SessionTestBuilder.NewSetRequest(exerciseId: 99)] };

            var act = () => _create.ExecuteAsync(request, CancellationToken.None);

            await act.Should().ThrowAsync<NotFoundException>().WithMessage(Messages.ExerciseNotFound);
            _sessions.DidNotReceive().Add(Arg.Any<WorkoutSession>());
            await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Create_ShouldNotQuery_WhenRequestIsInvalid()
        {
            var act = () => _create.ExecuteAsync(_request with { Sets = [] }, CancellationToken.None);

            await act.Should().ThrowAsync<ValidationException>();
            await _sessions.DidNotReceiveWithAnyArgs().GetByClientIdAsync(default, default);
        }

        [Fact]
        public async Task Get_ShouldReturnSessionOrThrowNotFound()
        {
            var saved = Saved(3);
            _sessions.GetByIdAsync(3, Arg.Any<CancellationToken>()).Returns(saved);
            var useCase = new GetWorkoutSessionUseCase(_sessions);

            (await useCase.ExecuteAsync(3, CancellationToken.None)).Id.Should().Be(3);
            var act = () => useCase.ExecuteAsync(4, CancellationToken.None);
            await act.Should().ThrowAsync<NotFoundException>().WithMessage(Messages.WorkoutSessionNotFount);
        }

        [Fact]
        public async Task List_ShouldKeepPagingData()
        {
            var paging = new PaginationParameters { Page = 2, PageSize = 5 };
            var saved = Saved(3);
            _sessions.ListAsync(paging, Arg.Any<CancellationToken>())
                .Returns(new PagedResponse<WorkoutSession>([saved], 2, 5, 6));

            var page = await new ListWorkoutSessionUseCase(_sessions).ExecuteAsync(paging, CancellationToken.None);

            page.Items.Single().Id.Should().Be(3);
            (page.Page, page.PageSize, page.TotalCount).Should().Be((2, 5, 6));
        }

        [Fact]
        public void ToResponse_ShouldKeepTypedWeightAndOrderSets()
        {
            var session = SessionTestBuilder.NewSession();
            var first = SessionTestBuilder.AddSetTo(session, 45, WeightType.Lb, 10, observations: "Leve");
            var second = SessionTestBuilder.AddSetTo(session, 12, WeightType.Plate, setType: SetType.Drop);
            second.MarkAsPersonalRecord();
            // O banco não garante a ordem das séries: inverte o Order sem mexer na posição da lista.
            typeof(SessionSet).GetProperty(nameof(SessionSet.Order))!.SetValue(first, 3);

            var sets = session.ToResponse().Sets;

            sets.Select(s => s.Order).Should().Equal(2, 3);
            sets.First().Should().BeEquivalentTo(new
            {
                SetType = SetType.Drop, Weight = 12m, WeightType = WeightType.Plate, WeightKg = (decimal?)null,
                Reps = 8, Observations = (string?)null, IsPersonalRecord = true
            });
            sets.Last().Should().BeEquivalentTo(new
            {
                SetType = SetType.Working, Weight = 45m, WeightType = WeightType.Lb, WeightKg = 20.41m,
                Reps = 10, Observations = "Leve", IsPersonalRecord = false
            });
        }
    }
}
