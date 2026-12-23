using FluentAssertions;
using FluentValidation;
using NSubstitute;
using ProjetoAcademiaAPI.Application.Common;
using ProjetoAcademiaAPI.Application.Features.Exercises.Requests;
using ProjetoAcademiaAPI.Application.Features.Exercises.UseCases;
using ProjetoAcademiaAPI.Application.Features.Exercises.Validators;
using ProjetoAcademiaAPI.Application.Interfaces;
using ProjetoAcademiaAPI.Application.Interfaces.Repositories;
using ProjetoAcademiaAPI.Domain.Common;
using ProjetoAcademiaAPI.Domain.Entities;
using ProjetoAcademiaAPI.Domain.Enums;
using ProjetoAcademiaAPI.Domain.Exceptions;
using ProjetoAcademiaAPI.UnitTests.Helpers;

namespace ProjetoAcademiaAPI.UnitTests.Application.Exercises
{
    public sealed class ExerciseUseCasesTests
    {
        private readonly IExerciseRepository _repository = Substitute.For<IExerciseRepository>();
        private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
        private readonly ICurrentUser _currentUser = Substitute.For<ICurrentUser>();
        private readonly UpdateExerciseUseCase _update;

        public ExerciseUseCasesTests()
        {
            _currentUser.UserId.Returns(Guid.NewGuid());
            _update = new(_repository, _unitOfWork, new UpdateExerciseRequestValidator());
        }

        private Exercise Existing(long id, bool global = false)
        {
            var exercise = new Exercise(global ? null : _currentUser.UserId, "Rosca", MuscleGroup.Biceps, null).WithId(id);
            _repository.GetByIdAsync(id, Arg.Any<CancellationToken>()).Returns(exercise);
            _repository.GetByIdReadOnlyAsync(id, Arg.Any<CancellationToken>()).Returns(exercise);
            return exercise;
        }

        [Fact]
        public async Task Create_ShouldSaveExerciseForCurrentUser()
        {
            Exercise? added = null;
            _repository.When(r => r.Add(Arg.Any<Exercise>())).Do(call => added = call.Arg<Exercise>());
            _repository.GetByIdReadOnlyAsync(Arg.Any<long>(), Arg.Any<CancellationToken>()).Returns(_ => added);
            var useCase = new CreateExerciseUseCase(_repository, _unitOfWork, _currentUser, new CreateExerciseRequestValidator());

            var response = await useCase.ExecuteAsync(new("Rosca", MuscleGroup.Biceps, null), CancellationToken.None);

            added!.UserId.Should().Be(_currentUser.UserId);
            response.IsGlobal.Should().BeFalse();
            await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Create_ShouldNotSave_WhenRequestIsInvalid()
        {
            var useCase = new CreateExerciseUseCase(_repository, _unitOfWork, _currentUser, new CreateExerciseRequestValidator());

            var act = () => useCase.ExecuteAsync(new("", MuscleGroup.Biceps, null), CancellationToken.None);

            await act.Should().ThrowAsync<ValidationException>();
            _repository.ReceivedCalls().Should().BeEmpty();
        }

        [Fact]
        public async Task Update_ShouldChangeAndSave()
        {
            Existing(5);

            var response = await _update.ExecuteAsync(5, new("Rosca Direta", MuscleGroup.Biceps, "obs"), CancellationToken.None);

            response.Name.Should().Be("Rosca Direta");
            await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Update_ShouldNotSave_WhenExerciseIsGlobal()
        {
            Existing(5, global: true);

            var act = () => _update.ExecuteAsync(5, new("Outro", MuscleGroup.Back, null), CancellationToken.None);

            await act.Should().ThrowAsync<DomainException>().WithMessage(Messages.UpdateGlobalExerciseNotAllowed);
            await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Archive_ShouldNotSave_WhenExerciseIsGlobal()
        {
            Existing(5, global: true);

            var act = () => new ArchiveExerciseUseCase(_repository, _unitOfWork).ExecuteAsync(5, CancellationToken.None);

            await act.Should().ThrowAsync<DomainException>();
            await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task ArchiveAndUnarchive_ShouldSaveNewState()
        {
            Existing(5);

            var archived = await new ArchiveExerciseUseCase(_repository, _unitOfWork).ExecuteAsync(5, CancellationToken.None);
            var unarchived = await new UnarchiveExerciseUseCase(_repository, _unitOfWork).ExecuteAsync(5, CancellationToken.None);

            archived.IsArchived.Should().BeTrue();
            unarchived.IsArchived.Should().BeFalse();
            await _unitOfWork.Received(2).SaveChangesAsync(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task UseCases_ShouldThrowNotFound_WhenExerciseDoesNotExist()
        {
            Func<Task>[] acts =
            [
                () => new GetExerciseUseCase(_repository).ExecuteAsync(1, CancellationToken.None),
                () => _update.ExecuteAsync(1, new("Rosca", MuscleGroup.Biceps, null), CancellationToken.None),
                () => new ArchiveExerciseUseCase(_repository, _unitOfWork).ExecuteAsync(1, CancellationToken.None),
                () => new UnarchiveExerciseUseCase(_repository, _unitOfWork).ExecuteAsync(1, CancellationToken.None)
            ];

            foreach (var act in acts)
                await act.Should().ThrowAsync<NotFoundException>().WithMessage(Messages.ExerciseNotFound);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task List_ShouldChooseQueryByIncludeArchived(bool includeArchived)
        {
            var paging = new PaginationParameters();
            var active = new PagedResponse<Exercise>([new Exercise(null, "Ativo", MuscleGroup.Back, null)], 1, 20, 1);
            var all = new PagedResponse<Exercise>([new Exercise(null, "Todos", MuscleGroup.Back, null)], 1, 20, 1);
            _repository.ListAsync("a", MuscleGroup.Back, paging, Arg.Any<CancellationToken>()).Returns(active);
            _repository.ListIncludingArchivedAsync("a", MuscleGroup.Back, paging, Arg.Any<CancellationToken>()).Returns(all);
            var useCase = new ListExercisesUseCase(_repository, new ListExercisesRequestValidator());

            var page = await useCase.ExecuteAsync(new("a", MuscleGroup.Back, includeArchived), paging, CancellationToken.None);

            page.Items.Single().Name.Should().Be(includeArchived ? "Todos" : "Ativo");
        }
    }
}
