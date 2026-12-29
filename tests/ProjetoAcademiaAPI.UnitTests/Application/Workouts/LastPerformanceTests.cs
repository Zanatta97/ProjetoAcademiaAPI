using FluentAssertions;
using NSubstitute;
using ProjetoAcademiaAPI.Application.Features.Workouts.Mappings;
using ProjetoAcademiaAPI.Application.Features.Workouts.Responses;
using ProjetoAcademiaAPI.Application.Features.Workouts.UseCases;
using ProjetoAcademiaAPI.Application.Interfaces.Repositories;
using ProjetoAcademiaAPI.Domain.Common;
using ProjetoAcademiaAPI.Domain.Enums;
using ProjetoAcademiaAPI.Domain.Exceptions;
using ProjetoAcademiaAPI.UnitTests.Helpers;

namespace ProjetoAcademiaAPI.UnitTests.Application.Workouts
{
    public sealed class LastPerformanceTests
    {
        private readonly IWorkoutRepository _workouts = Substitute.For<IWorkoutRepository>();
        private readonly IWorkoutSessionRepository _sessions = Substitute.For<IWorkoutSessionRepository>();
        private readonly GetLastPerformanceUseCase _useCase;

        public LastPerformanceTests()
        {
            _useCase = new(_workouts, _sessions);
        }

        [Fact]
        public void ToLastPerformance_ShouldNumberSetsWithinExerciseAndType()
        {
            var session = SessionTestBuilder.NewSession();
            SessionTestBuilder.AddSetTo(session, 20, setType: SetType.WarmUp);
            SessionTestBuilder.AddSetTo(session, 60);
            SessionTestBuilder.AddSetTo(session, 8, WeightType.Plate, 12, exerciseId: 2);
            SessionTestBuilder.AddSetTo(session, 140, WeightType.Lb, 6, observations: "Última");

            // Invertidas: quem numera é a ordem de conclusão, não a da consulta.
            var result = session.Sets.Reverse().ToLastPerformance().ToDictionary(e => e.ExerciseId, e => e.Sets);

            result.Should().HaveCount(2);
            result[1].Where(s => s.SetType == SetType.WarmUp).Should().Equal(
                new LastSetResponse(SetType.WarmUp, 1, 20, WeightType.Kg, 8, null));
            result[1].Where(s => s.SetType == SetType.Working).Should().Equal(
                new LastSetResponse(SetType.Working, 1, 60, WeightType.Kg, 8, null),
                new LastSetResponse(SetType.Working, 2, 140, WeightType.Lb, 6, "Última"));
            result[2].Should().Equal(new LastSetResponse(SetType.Working, 1, 8, WeightType.Plate, 12, null));
        }

        [Fact]
        public async Task Execute_ShouldReturnSetsOfTheWorkout()
        {
            var workout = WorkoutTestBuilder.NewWorkout().WithId(4);
            _workouts.GetByIdReadOnlyAsync(4, Arg.Any<CancellationToken>()).Returns(workout);
            _sessions.ListLastSetsByWorkoutAsync(4, Arg.Any<CancellationToken>()).Returns([SessionTestBuilder.NewSet(60)]);

            var result = await _useCase.ExecuteAsync(4, CancellationToken.None);

            result.Single().Sets.Single().Weight.Should().Be(60);
        }

        [Fact]
        public async Task Execute_ShouldReturnEmpty_WhenWorkoutWasNeverDone()
        {
            var workout = WorkoutTestBuilder.NewWorkout().WithId(4);
            _workouts.GetByIdReadOnlyAsync(4, Arg.Any<CancellationToken>()).Returns(workout);
            _sessions.ListLastSetsByWorkoutAsync(4, Arg.Any<CancellationToken>()).Returns([]);

            (await _useCase.ExecuteAsync(4, CancellationToken.None)).Should().BeEmpty();
        }

        [Fact]
        public async Task Execute_ShouldThrowNotFound_WhenWorkoutDoesNotExist()
        {
            var act = () => _useCase.ExecuteAsync(1, CancellationToken.None);

            await act.Should().ThrowAsync<NotFoundException>().WithMessage(Messages.WorkoutNotFound);
            await _sessions.DidNotReceiveWithAnyArgs().ListLastSetsByWorkoutAsync(default, default);
        }
    }
}
