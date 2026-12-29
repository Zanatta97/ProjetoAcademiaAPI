using System.Net;
using ProjetoAcademiaAPI.IntegrationTest.Infrastructure;
using static ProjetoAcademiaAPI.IntegrationTest.Infrastructure.WorkoutPayloads;

namespace ProjetoAcademiaAPI.IntegrationTest.Endpoints
{
    [Collection(ApiCollection.Name)]
    public sealed class WeeklyDashboardTests(ApiFixture fixture)
    {
        // Quarta-feira: a API deve voltar para a segunda, dia 5.
        private const string Url = "/api/dashboard/weekly?startDate=2026-01-07";

        private static Task AddCardioAsync(HttpClient client, DateTimeOffset start, int minutes) =>
            client.PostJsonAsync("/api/cardio-sessions",
                new { clientId = Guid.NewGuid(), startedAt = start, finishedAt = start.AddMinutes(minutes) });

        [Fact]
        public async Task Weekly_ShouldSummarizeTheWeekInUserTimeZone()
        {
            var client = await fixture.CreateUserClientAsync();
            var workoutId = (await client.PostJsonAsync("/api/workouts", Workout("Seg e qui", Exercise(BenchPressId)))).Id();
            var archivedId = (await client.PostJsonAsync("/api/workouts", Workout("Arquivado", Exercise(BenchPressId)))).Id();
            await client.PostJsonAsync($"/api/workouts/{archivedId}/archive", new { }, HttpStatusCode.OK);

            // Domingos às 23h já são segunda em UTC: contam no dia local.
            (DateTimeOffset Start, SetBody Set)[] sessions =
            [
                (January(4, 23), Kg(50, 10)),   // semana anterior: 500
                (January(5), Lb(100, 10)),      // 453,60
                (January(11, 23), Plate(10, 10)), // 500
                (January(12, 0), Kg(99, 10))    // semana seguinte
            ];
            foreach (var (start, set) in sessions)
                await client.PostJsonAsync("/api/workout-sessions", Session(workoutId, start, set));
            await client.PostJsonAsync("/api/workout-sessions", Session(workoutId, January(8), Kg(20, 10), Kg(21, 10))); // 410

            await AddCardioAsync(client, January(4, 23), 10);
            await AddCardioAsync(client, January(6), 30);
            await AddCardioAsync(client, January(11, 23), 20);

            var week = await client.GetJsonAsync(Url);
            var days = week.Array("days");

            Assert.Equal(("2026-01-05", "2026-01-11"), (week.Text("weekStart"), week.Text("weekEnd")));
            Assert.Equal("America/Sao_Paulo", week.Text("timeZone"));
            Assert.Equal((2, 3), (week.GetProperty("workouts").Number("planned"), week.GetProperty("workouts").Number("completed")));
            Assert.Equal(1363.60m, week.Decimal("weekTotalVolumeKg"));
            Assert.Equal(500m, week.Decimal("previousWeekTotalVolumeKg"));
            Assert.Equal(3 * 45 * 60, week.Number("activeWorkoutTimeSeconds"));
            Assert.Equal(3 * 45 * 60 + 50 * 60, week.Number("totalActiveTimeSeconds"));
            Assert.Equal((50, 0, 2), (week.GetProperty("cardioProgress").Number("minutesCompleted"),
                week.GetProperty("cardioProgress").Number("goalMinutes"), week.GetProperty("cardioProgress").Number("sessionCount")));
            Assert.Equal(workoutId, Assert.Single(week.Array("weeklyWorkouts")).Id());

            Assert.Equal(Enumerable.Range(5, 7).Select(d => $"2026-01-{d:00}"), days.Select(d => d.Text("date")));
            Assert.Equal([1, 0, 0, 1, 0, 0, 0], days.Select(d => d.Array("plannedWorkoutIds").Length));
            Assert.Equal([1, 0, 0, 1, 0, 0, 1], days.Select(d => d.Array("sessions").Length));
            Assert.Equal([0, 30, 0, 0, 0, 0, 20], days.Select(d => d.Number("cardioMinutesCompleted")));
            Assert.Equal(500m, days[6].Array("sessions")[0].Decimal("totalVolumeKg"));
        }

        [Fact]
        public async Task Weekly_ShouldBeEmpty_WhenOnlyOtherUserTrained()
        {
            var owner = await fixture.CreateUserClientAsync();
            var other = await fixture.CreateUserClientAsync();
            var workoutId = (await owner.PostJsonAsync("/api/workouts", Workout("Treino", Exercise(BenchPressId)))).Id();
            await owner.PostJsonAsync("/api/workout-sessions", Session(workoutId, January(4), Kg(60)));
            await owner.PostJsonAsync("/api/workout-sessions", Session(workoutId, January(5), Kg(60)));
            await AddCardioAsync(owner, January(5), 30);

            var week = await other.GetJsonAsync(Url);

            Assert.Equal((0m, 0m), (week.Decimal("weekTotalVolumeKg"), week.Decimal("previousWeekTotalVolumeKg")));
            Assert.Equal(0, week.Number("totalActiveTimeSeconds"));
            Assert.Empty(week.Array("weeklyWorkouts"));
            Assert.All(week.Array("days"), d => Assert.Empty(d.Array("sessions")));
        }

        [Fact]
        public async Task Weekly_ShouldCountPersonalRecordsOfEachSession()
        {
            var client = await fixture.CreateUserClientAsync();
            var workoutId = (await client.PostJsonAsync("/api/workouts", Workout("Treino", Exercise(BenchPressId)))).Id();
            await client.PostJsonAsync("/api/workout-sessions", Session(workoutId, January(5), Kg(60)));
            await client.PostJsonAsync("/api/workout-sessions", Session(workoutId, January(6), Kg(61), Kg(61), Kg(62)));

            var days = (await client.GetJsonAsync(Url)).Array("days");

            Assert.Equal(0, days[0].Array("sessions")[0].Number("personalRecordCount"));
            Assert.Equal(2, days[1].Array("sessions")[0].Number("personalRecordCount"));
        }
    }
}
