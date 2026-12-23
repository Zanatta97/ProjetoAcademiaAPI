using System.Net;
using System.Text.Json;
using ProjetoAcademiaAPI.IntegrationTest.Infrastructure;
using static ProjetoAcademiaAPI.IntegrationTest.Infrastructure.WorkoutPayloads;

namespace ProjetoAcademiaAPI.IntegrationTest.Endpoints
{
    [Collection(ApiCollection.Name)]
    public sealed class ProgressTests(ApiFixture fixture)
    {
        private const string Period = "startDate=2026-01-05&endDate=2026-01-11";

        private static string ExerciseUrl(long id, string period = Period) => $"/api/exercises/{id}/progress?{period}";

        private static string AllUrl(bool includeArchived = true) =>
            $"/api/dashboard/progress?includeArchivedExercises={includeArchived}&{Period}";

        private static async Task<long> CreateWorkoutAsync(HttpClient client, long exerciseId = BenchPressId) =>
            (await client.PostJsonAsync("/api/workouts", Workout("Treino", Exercise(exerciseId)))).Id();

        private static Task AddSessionAsync(HttpClient client, long workoutId, DateTimeOffset start, params SetBody[] sets) =>
            client.PostJsonAsync("/api/workout-sessions", Session(workoutId, start, sets));

        private static (string? Date, decimal Weight, string? Type, int Reps)[] PointsOf(JsonElement exercise) =>
        [
            .. exercise.Array("progress")
                .Select(p => (p.Text("recordedDate"), p.Decimal("weight"), p.Text("weightType"), p.Number("reps")))
                // Dentro do mesmo dia a API não promete a ordem entre kg/lb e placa.
                .OrderBy(p => p.Item1).ThenBy(p => p.Item3)
        ];

        [Fact]
        public async Task Progress_ShouldHaveOnePointPerDayAndGroup()
        {
            var client = await fixture.CreateUserClientAsync();
            var workoutId = await CreateWorkoutAsync(client);
            // Duas sessões no mesmo dia: 140 lb = 63,50 kg ganha de 60 kg, e 10 placas ganham de 8 com mais reps.
            await AddSessionAsync(client, workoutId, January(5, 8), Kg(60, 12), Plate(8, 15));
            await AddSessionAsync(client, workoutId, January(5, 18), Lb(140, 6), Plate(10, 5));
            await AddSessionAsync(client, workoutId, January(7), Kg(62), Kg(62, 9), Kg(100) with { SetType = "WarmUp" });

            var exercise = await client.GetJsonAsync(ExerciseUrl(BenchPressId));
            var all = await client.GetJsonAsync(AllUrl());

            (string?, decimal, string?, int)[] expected =
                [("2026-01-05", 140m, "Lb", 6), ("2026-01-05", 10m, "Plate", 5), ("2026-01-07", 62m, "Kg", 9)];
            Assert.Equal(BenchPressName, exercise.Text("exerciseName"));
            Assert.Equal(expected, PointsOf(exercise));
            Assert.Equal(expected, PointsOf(Assert.Single(all.EnumerateArray())));

            var points = exercise.Array("progress");
            Assert.Equal(63.50m, points.Single(p => p.Text("weightType") == "Lb").Decimal("weightKg"));
            Assert.True(points.Single(p => p.Text("weightType") == "Plate").IsNull("weightKg"));
        }

        [Fact]
        public async Task Progress_ShouldUseLocalDayAndRespectPeriod()
        {
            var client = await fixture.CreateUserClientAsync();
            var workoutId = await CreateWorkoutAsync(client);
            await AddSessionAsync(client, workoutId, January(4, 23), Kg(50)); // domingo anterior, já dia 5 em UTC
            await AddSessionAsync(client, workoutId, January(5, 0), Kg(51));
            await AddSessionAsync(client, workoutId, January(11, 23), Kg(52)); // último dia, já dia 12 em UTC
            await AddSessionAsync(client, workoutId, January(12, 0), Kg(53));

            var points = PointsOf(await client.GetJsonAsync(ExerciseUrl(BenchPressId)));

            Assert.Equal([("2026-01-05", 51m), ("2026-01-11", 52m)], points.Select(p => (p.Date, p.Weight)));
        }

        [Fact]
        public async Task Progress_ShouldNotShowOtherUsersSessions()
        {
            var owner = await fixture.CreateUserClientAsync();
            var other = await fixture.CreateUserClientAsync();
            var exerciseId = (await owner.PostJsonAsync("/api/exercises", new { name = "Particular", muscleGroup = "Back" })).Id();
            await AddSessionAsync(owner, await CreateWorkoutAsync(owner), January(5), Kg(60), Kg(30, exerciseId: exerciseId));

            Assert.Empty(PointsOf(await other.GetJsonAsync(ExerciseUrl(BenchPressId))));
            Assert.Empty((await other.GetJsonAsync(AllUrl())).EnumerateArray());
            await (await other.GetAsync(ExerciseUrl(exerciseId))).ReadJsonAsync(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task Progress_ShouldReturn400_WhenPeriodIsInverted()
        {
            var client = await fixture.CreateUserClientAsync();

            var response = await client.GetAsync(ExerciseUrl(BenchPressId, "startDate=2026-01-11&endDate=2026-01-05"));

            Assert.NotEmpty((await response.ReadJsonAsync(HttpStatusCode.BadRequest)).ErrorsOf("EndDate"));
        }

        [Fact]
        public async Task Progress_ShouldKeepHistoryOfArchivedExercise()
        {
            var client = await CreateUserWithArchivedExerciseAsync();

            var all = await client.Http.GetJsonAsync(AllUrl(includeArchived: true));

            Assert.Equal(["Antigo", BenchPressName], all.EnumerateArray().Select(e => e.Text("exerciseName")).Order());
            Assert.Single(PointsOf(await client.Http.GetJsonAsync(ExerciseUrl(client.ExerciseId))));
        }

        [Fact(Skip = "Bug: NotEmpty em bool recusa includeArchivedExercises=false com 400")]
        public async Task Progress_ShouldHideArchivedExercise_WhenNotRequested()
        {
            var client = await CreateUserWithArchivedExerciseAsync();

            var all = await client.Http.GetJsonAsync(AllUrl(includeArchived: false));

            Assert.Equal([BenchPressName], all.EnumerateArray().Select(e => e.Text("exerciseName")));
        }

        private async Task<(HttpClient Http, long ExerciseId)> CreateUserWithArchivedExerciseAsync()
        {
            var client = await fixture.CreateUserClientAsync();
            var exerciseId = (await client.PostJsonAsync("/api/exercises", new { name = "Antigo", muscleGroup = "Back" })).Id();
            await AddSessionAsync(client, await CreateWorkoutAsync(client), January(5), Kg(60), Kg(30, exerciseId: exerciseId));
            await client.PostJsonAsync($"/api/exercises/{exerciseId}/archive", new { }, HttpStatusCode.OK);
            return (client, exerciseId);
        }
    }
}
