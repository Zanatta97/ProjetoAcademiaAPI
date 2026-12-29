using FluentAssertions;
using FluentValidation;
using NSubstitute;
using ProjetoAcademiaAPI.Application.Features.Dashboard.Responses;
using ProjetoAcademiaAPI.Application.Features.Dashboard.UseCases;
using ProjetoAcademiaAPI.Application.Features.Dashboard.Validators;
using ProjetoAcademiaAPI.Application.Interfaces;
using ProjetoAcademiaAPI.Application.Interfaces.Repositories;
using ProjetoAcademiaAPI.Domain.Common;
using ProjetoAcademiaAPI.Domain.Entities;
using ProjetoAcademiaAPI.Domain.Enums;
using ProjetoAcademiaAPI.Domain.Exceptions;
using ProjetoAcademiaAPI.UnitTests.Helpers;

namespace ProjetoAcademiaAPI.UnitTests.Application.Dashboard
{
    public sealed class DashboardUseCasesTests
    {
        private static readonly DateOnly Monday = new(2026, 1, 5);

        private readonly IWorkoutSessionRepository _sessions = Substitute.For<IWorkoutSessionRepository>();
        private readonly ICardioSessionRepository _cardios = Substitute.For<ICardioSessionRepository>();
        private readonly IWorkoutRepository _workouts = Substitute.For<IWorkoutRepository>();
        private readonly IExerciseRepository _exercises = Substitute.For<IExerciseRepository>();
        private readonly IUserProfileRepository _profiles = Substitute.For<IUserProfileRepository>();
        private readonly ICurrentUser _currentUser = Substitute.For<ICurrentUser>();
        private readonly GetWeeklyDashboardUseCase _weekly;
        private readonly GetExerciseProgressUseCase _progress;
        private readonly GetAllExercisesProgressUseCase _allProgress;

        public DashboardUseCasesTests()
        {
            _currentUser.UserId.Returns(Guid.NewGuid());
            _weekly = new(_profiles, _sessions, _workouts, _cardios, _currentUser);
            _progress = new(_sessions, _exercises, _profiles, _currentUser, new GetExerciseProgressRequestValidator());
            _allProgress = new(_exercises, _currentUser, _profiles, _sessions, new GetAllExerciseProgressRequestValidator());

            SaveWeek([], []);
        }

        private void SaveWeek(WorkoutSession[] sessions, CardioSession[] cardios, params Workout[] workouts)
        {
            _sessions.GetByPeriodAsync(default, default, default).ReturnsForAnyArgs(sessions);
            _cardios.GetByPeriodAsync(default, default, default).ReturnsForAnyArgs(cardios);
            _workouts.ListWithChildrenAsync(default).ReturnsForAnyArgs(workouts);
        }

        private void SaveProfile(string timeZone, int cardioGoal = 0)
        {
            var profile = new UserProfile(_currentUser.UserId);
            profile.Update(null, null, cardioGoal, 90, timeZone);
            _profiles.GetByIdReadOnlyAsync(_currentUser.UserId, Arg.Any<CancellationToken>()).Returns(profile);
            _profiles.GetByIdAsync(_currentUser.UserId, Arg.Any<CancellationToken>()).Returns(profile);
        }

        private Task<WeeklyDashboardResponse> GetWeekAsync(DateOnly? date) =>
            _weekly.ExecuteAsync(new(date), CancellationToken.None);

        private static DateTimeOffset Utc(int day, int hour) => new(2026, 1, day, hour, 0, 0, TimeSpan.Zero);

        [Theory]
        [InlineData(5)]
        [InlineData(8)]
        [InlineData(11)]
        public async Task Weekly_ShouldQueryFromMondayToSundayInLocalTime(int day)
        {
            _sessions.SumVolumeByPeriodAsync(Utc(5, 3).AddDays(-7), Utc(5, 3), Arg.Any<CancellationToken>()).Returns(500);

            var week = await GetWeekAsync(new DateOnly(2026, 1, day));

            (week.WeekStart, week.WeekEnd).Should().Be((Monday, Monday.AddDays(6)));
            week.PreviousWeekTotalVolumeKg.Should().Be(500);
            // Sem perfil salvo vale São Paulo: a semana começa às 3h UTC.
            await _sessions.Received(1).GetByPeriodAsync(Utc(5, 3), Utc(12, 3), Arg.Any<CancellationToken>());
            await _cardios.Received(1).GetByPeriodAsync(Utc(5, 3), Utc(12, 3), Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Weekly_ShouldUseCurrentWeek_WhenDateIsNotInformed()
        {
            var week = await GetWeekAsync(null);

            week.WeekStart.DayOfWeek.Should().Be(DayOfWeek.Monday);
            // Folga de um dia: o teste pode rodar na virada da semana ou em outro fuso.
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            today.Should().BeOnOrAfter(week.WeekStart.AddDays(-1)).And.BeOnOrBefore(week.WeekEnd.AddDays(1));
        }

        [Fact]
        public async Task Weekly_ShouldPlaceSessionsAndCardioInTheDayOfUserTimeZone()
        {
            SaveProfile("Asia/Tokyo", cardioGoal: 150);
            var workout = new Workout(_currentUser.UserId, "Treino", DaysOfWeek.Tuesday | DaysOfWeek.Sunday, null).WithId(4);
            var session = SessionTestBuilder.NewSession(Utc(5, 16), minutes: 30, workoutId: 4).WithId(7); // terça, 1h em Tóquio
            SessionTestBuilder.AddSetTo(session, 10, WeightType.Plate, 10);
            SessionTestBuilder.AddSetTo(session, 11, WeightType.Plate, 10).MarkAsPersonalRecord();
            var cardio = new CardioSession(_currentUser.UserId, Guid.NewGuid(), Utc(10, 16), Utc(10, 16).AddMinutes(20)); // domingo
            SaveWeek([session], [cardio], workout);

            var week = await GetWeekAsync(Monday);

            week.TimeZone.Should().Be("Asia/Tokyo");
            week.Days.Select(d => d.Date).Should().Equal(Enumerable.Range(0, 7).Select(Monday.AddDays));
            week.Days.Select(d => d.PlannedWorkoutIds.Count).Should().Equal(0, 1, 0, 0, 0, 0, 1);
            week.Days.Select(d => d.Sessions.Count).Should().Equal(0, 1, 0, 0, 0, 0, 0);
            week.Days.Select(d => d.CardioMinutesCompleted).Should().Equal(0, 0, 0, 0, 0, 0, 20);
            week.Days[1].Sessions.Single().Should().BeEquivalentTo(
                new { Id = 7L, WorkoutId = 4L, DurationSeconds = 1800, TotalVolumeKg = 1050m, PersonalRecordCount = 1 });
            week.Workouts.Should().Be(new WorkoutCountResponse(2, 1));
            week.WeekTotalVolumeKg.Should().Be(1050);
            week.CardioProgress.Should().Be(new CardioProgressResponse(20, 150, 1));
            (week.ActiveWorkoutTimeSeconds, week.TotalActiveTimeSeconds).Should().Be((1800, 3000));
        }

        [Fact]
        public async Task Progress_ShouldQueryWholeLocalDays()
        {
            SaveProfile("Asia/Tokyo");
            _exercises.GetByIdAsync(3, Arg.Any<CancellationToken>()).Returns(new Exercise(null, "Remada", MuscleGroup.Back, null));
            // O último dia entra inteiro: o fim, exclusivo, é a meia-noite seguinte em Tóquio.
            _sessions.ListBestSetsByPeriodAndExerciseAsync(Utc(4, 15), Utc(6, 15), 3, Arg.Any<CancellationToken>())
                .Returns([SessionTestBuilder.NewSet(60)]);

            var response = await _progress.ExecuteAsync(3, new(Monday, Monday.AddDays(1)), CancellationToken.None);

            response.ExerciseName.Should().Be("Remada");
            response.Progress.Should().ContainSingle().Which.Weight.Should().Be(60);
        }

        [Fact]
        public async Task Progress_ShouldThrow_WhenExerciseDoesNotExistOrPeriodIsInverted()
        {
            var missing = () => _progress.ExecuteAsync(3, new(Monday, Monday), CancellationToken.None);
            var inverted = () => _progress.ExecuteAsync(3, new(Monday, Monday.AddDays(-1)), CancellationToken.None);

            await missing.Should().ThrowAsync<NotFoundException>().WithMessage(Messages.ExerciseNotFound);
            await inverted.Should().ThrowAsync<ValidationException>();
        }

        [Fact]
        public async Task AllProgress_ShouldSplitSetsByExercise()
        {
            var session = SessionTestBuilder.NewSession();
            SessionTestBuilder.AddSetTo(session, 60, exerciseId: 1);
            SessionTestBuilder.AddSetTo(session, 10, WeightType.Plate, exerciseId: 2);
            _sessions.ListBestSetsByPeriodAndExerciseAsync(default, default, default, default).ReturnsForAnyArgs([.. session.Sets]);
            _exercises.ListByIdsAsync(Arg.Any<IEnumerable<long>>(), true, Arg.Any<CancellationToken>()).Returns(
            [
                new Exercise(null, "Remada", MuscleGroup.Back, null).WithId(2),
                new Exercise(null, "Supino", MuscleGroup.Chest, null).WithId(1)
            ]);

            var response = await _allProgress.ExecuteAsync(new(true, Monday, Monday), CancellationToken.None);

            response.Select(e => (e.ExerciseName, e.Progress.Single().Weight)).Should().Equal(("Remada", 10), ("Supino", 60));
        }
    }
}
