using FluentAssertions;
using FluentValidation;
using NSubstitute;
using ProjetoAcademiaAPI.Application.Features.Workouts.Mappings;
using ProjetoAcademiaAPI.Application.Features.Workouts.Requests;
using ProjetoAcademiaAPI.Application.Features.Workouts.UseCases;
using ProjetoAcademiaAPI.Application.Features.Workouts.Validators;
using ProjetoAcademiaAPI.Application.Interfaces;
using ProjetoAcademiaAPI.Application.Interfaces.Repositories;
using ProjetoAcademiaAPI.Domain.Entities;
using ProjetoAcademiaAPI.Domain.Enums;
using ProjetoAcademiaAPI.Domain.Exceptions;
using ProjetoAcademiaAPI.UnitTests.Helpers;

namespace ProjetoAcademiaAPI.UnitTests.Application.Workouts
{
    public sealed class WorkoutUseCasesTests
    {
        private readonly IWorkoutRepository _workouts = Substitute.For<IWorkoutRepository>();
        private readonly IExerciseRepository _exercises = Substitute.For<IExerciseRepository>();
        private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
        private readonly ICurrentUser _currentUser = Substitute.For<ICurrentUser>();
        private readonly CreateWorkoutUseCase _create;
        private readonly UpdateWorkoutUseCase _update;

        public WorkoutUseCasesTests()
        {
            _currentUser.UserId.Returns(Guid.NewGuid());
            _create = new(_workouts, _exercises, _unitOfWork, _currentUser, new CreateWorkoutRequestValidator());
            _update = new(_workouts, _exercises, _unitOfWork, new UpdateWorkoutRequestValidator());
        }

        private static WorkoutExerciseRequest[] TwoExercises() =>
        [
            WorkoutTestBuilder.NewExerciseRequest(20, 60, WorkoutTestBuilder.NewPlannedSetRequest(targetRepsMin: 6, targetRepsMax: 8)),
            WorkoutTestBuilder.NewExerciseRequest(10, null, WorkoutTestBuilder.NewPlannedSetRequest())
        ];

        private void AllExercisesExist(bool exist) =>
            _exercises.AllExistsAsync(Arg.Any<IEnumerable<long>>(), Arg.Any<CancellationToken>()).Returns(exist);

        // O EF preenche a navegação Exercise ao recarregar a ficha; aqui o dublê faz esse papel.
        private static Workout Reloaded(Workout workout)
        {
            foreach (var item in workout.Exercises)
                item.WithExercise(new Exercise(null, $"Exercício {item.ExerciseId}", MuscleGroup.Chest, null));
            return workout;
        }

        [Fact]
        public async Task Create_ShouldBuildWorkoutForCurrentUser()
        {
            AllExercisesExist(true);
            Workout? added = null;
            _workouts.When(r => r.Add(Arg.Any<Workout>())).Do(call => added = call.Arg<Workout>());
            _workouts.GetByIdAsync(Arg.Any<long>(), Arg.Any<CancellationToken>()).Returns(_ => Reloaded(added!));

            var response = await _create.ExecuteAsync(
                new("Treino A", null, DaysOfWeek.Monday, TwoExercises()), CancellationToken.None);

            added!.UserId.Should().Be(_currentUser.UserId);
            response.Exercises.Select(e => (e.ExerciseId, e.Order, e.RestSeconds))
                .Should().Equal((20, 1, (int?)60), (10, 2, null));
            response.Exercises[0].PlannedSets.Single().Should().BeEquivalentTo(
                new { Order = 1, Quantity = 3, SetType = SetType.Working, TargetRepsMin = 6, TargetRepsMax = 8 });
        }

        [Fact]
        public async Task Create_ShouldNotSave_WhenAnyExerciseDoesNotExist()
        {
            AllExercisesExist(false);

            var act = () => _create.ExecuteAsync(
                new("Treino A", null, DaysOfWeek.Monday, TwoExercises()), CancellationToken.None);

            await act.Should().ThrowAsync<NotFoundException>();
            _workouts.DidNotReceive().Add(Arg.Any<Workout>());
        }

        [Fact]
        public async Task Create_ShouldCheckEachExerciseOnce_WhenExerciseIsRepeated()
        {
            IEnumerable<long>? checkedIds = null;
            _exercises.AllExistsAsync(Arg.Do<IEnumerable<long>>(ids => checkedIds = [.. ids]), Arg.Any<CancellationToken>())
                .Returns(false);
            var repeated = WorkoutTestBuilder.NewExerciseRequest(7, 60, WorkoutTestBuilder.NewPlannedSetRequest());

            var act = () => _create.ExecuteAsync(
                new("Treino A", null, DaysOfWeek.Monday, [repeated, repeated]), CancellationToken.None);

            await act.Should().ThrowAsync<NotFoundException>();
            checkedIds.Should().Equal(7);
        }

        [Fact]
        public async Task Create_ShouldNotQuery_WhenRequestIsInvalid()
        {
            var act = () => _create.ExecuteAsync(new("", null, DaysOfWeek.Monday, []), CancellationToken.None);

            await act.Should().ThrowAsync<ValidationException>();
            _exercises.ReceivedCalls().Should().BeEmpty();
        }

        [Fact]
        public async Task Update_ShouldReplaceExercises()
        {
            AllExercisesExist(true);
            var workout = WorkoutTestBuilder.NewWorkout(_currentUser.UserId).WithId(4);
            WorkoutTestBuilder.AddExerciseTo(workout, 99);
            _workouts.GetByIdAsync(4, Arg.Any<CancellationToken>()).Returns(_ => Reloaded(workout));

            var response = await _update.ExecuteAsync(
                4, new("Treino B", "Nova", DaysOfWeek.Friday, TwoExercises()), CancellationToken.None);

            response.Name.Should().Be("Treino B");
            response.Exercises.Select(e => (e.ExerciseId, e.Order)).Should().Equal((20, 1), (10, 2));
            await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Update_ShouldReplaceExerciseObservations()
        {
            AllExercisesExist(true);
            var workout = WorkoutTestBuilder.NewWorkout(_currentUser.UserId).WithId(4);
            _workouts.GetByIdAsync(4, Arg.Any<CancellationToken>()).Returns(_ => Reloaded(workout));
            var exercise = TwoExercises()[0];

            var withText = await _update.ExecuteAsync(
                4, new("Treino", null, DaysOfWeek.Friday, [exercise with { Observations = "Banco no 3" }]), CancellationToken.None);
            var without = await _update.ExecuteAsync(
                4, new("Treino", null, DaysOfWeek.Friday, [exercise]), CancellationToken.None);

            withText.Exercises.Single().Observations.Should().Be("Banco no 3");
            without.Exercises.Single().Observations.Should().BeNull();
        }

        [Fact]
        public async Task Update_ShouldKeepWorkout_WhenAnyExerciseDoesNotExist()
        {
            AllExercisesExist(false);
            var workout = WorkoutTestBuilder.NewWorkout(_currentUser.UserId).WithId(4);
            WorkoutTestBuilder.AddExerciseTo(workout, 99);
            _workouts.GetByIdAsync(4, Arg.Any<CancellationToken>()).Returns(workout);

            var act = () => _update.ExecuteAsync(
                4, new("Treino B", null, DaysOfWeek.Friday, TwoExercises()), CancellationToken.None);

            await act.Should().ThrowAsync<NotFoundException>();
            workout.Name.Should().Be("Treino A");
            workout.Exercises.Single().ExerciseId.Should().Be(99);
        }

        [Fact]
        public async Task ArchiveAndUnarchive_ShouldSaveNewState()
        {
            var workout = WorkoutTestBuilder.NewWorkout().WithId(4);
            _workouts.GetByIdAsync(4, Arg.Any<CancellationToken>()).Returns(workout);

            await new ArchiveWorkoutUseCase(_workouts, _unitOfWork).ExecuteAsync(4, CancellationToken.None);
            workout.IsArchived.Should().BeTrue();

            await new UnarchiveWorkoutUseCase(_workouts, _unitOfWork).ExecuteAsync(4, CancellationToken.None);
            workout.IsArchived.Should().BeFalse();
            await _unitOfWork.Received(2).SaveChangesAsync(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task UseCases_ShouldThrowNotFound_WhenWorkoutDoesNotExist()
        {
            Func<Task>[] acts =
            [
                () => new GetWorkoutByIdUseCase(_workouts).ExecuteAsync(1, CancellationToken.None),
                () => _update.ExecuteAsync(1, new("Treino B", null, DaysOfWeek.Friday, TwoExercises()), CancellationToken.None),
                () => new ArchiveWorkoutUseCase(_workouts, _unitOfWork).ExecuteAsync(1, CancellationToken.None),
                () => new UnarchiveWorkoutUseCase(_workouts, _unitOfWork).ExecuteAsync(1, CancellationToken.None)
            ];

            foreach (var act in acts)
                await act.Should().ThrowAsync<NotFoundException>().WithMessage("Treino com ID 1 não encontrado.");
        }

        [Theory]
        [InlineData(false, "Ativo")]
        [InlineData(true, "Todos")]
        public async Task List_ShouldChooseQueryByIncludeArchived(bool includeArchived, string expected)
        {
            _workouts.ListAsync(Arg.Any<CancellationToken>()).Returns([WorkoutTestBuilder.NewWorkout(name: "Ativo")]);
            _workouts.ListIncludingArchivedAsync(Arg.Any<CancellationToken>()).Returns([WorkoutTestBuilder.NewWorkout(name: "Todos")]);

            var result = await new ListWorkoutsUseCase(_workouts).ExecuteAsync(includeArchived, CancellationToken.None);

            result.Single().Name.Should().Be(expected);
        }

        [Fact]
        public void ToResponse_ShouldOrderChildren_WhenDatabaseReturnsThemUnordered()
        {
            var workout = WorkoutTestBuilder.NewWorkout();
            var first = WorkoutTestBuilder.AddExerciseTo(workout, 1);
            WorkoutTestBuilder.AddExerciseTo(workout, 2);
            first.AddPlannedSet(1, SetType.WarmUp, 15, null, null);
            first.AddPlannedSet(3, SetType.Working, 8, null, null);
            SwapOrders(workout.Exercises.ToArray());
            SwapOrders(first.PlannedSets.ToArray());

            var response = Reloaded(workout).ToResponse();

            response.Exercises.Select(e => (e.ExerciseId, e.ExerciseName)).Should().Equal((2, "Exercício 2"), (1, "Exercício 1"));
            response.Exercises[1].PlannedSets.Select(s => s.SetType).Should().Equal(SetType.Working, SetType.WarmUp);
        }

        // O banco não garante a ordem dos filhos: inverte o Order sem mexer na posição da lista.
        private static void SwapOrders<T>(T[] pair)
        {
            var order = typeof(T).GetProperty("Order")!;
            order.SetValue(pair[0], 2);
            order.SetValue(pair[1], 1);
        }
    }
}
