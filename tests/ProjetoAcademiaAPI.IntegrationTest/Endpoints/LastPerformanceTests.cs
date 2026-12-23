using System.Net;
using System.Text.Json;
using ProjetoAcademiaAPI.IntegrationTest.Infrastructure;
using static ProjetoAcademiaAPI.IntegrationTest.Infrastructure.WorkoutPayloads;

namespace ProjetoAcademiaAPI.IntegrationTest.Endpoints
{
    [Collection(ApiCollection.Name)]
    public sealed class LastPerformanceTests(ApiFixture fixture)
    {
        private static string Url(long workoutId) => $"/api/workouts/{workoutId}/last-performance";

        private static async Task<long> CreateWorkoutAsync(HttpClient client) =>
            (await client.PostJsonAsync("/api/workouts", Workout("Treino", Exercise(BenchPressId), Exercise(PullUpId)))).Id();

        private static Task AddSessionAsync(HttpClient client, long workoutId, int day, params SetBody[] sets) =>
            client.PostJsonAsync("/api/workout-sessions", Session(workoutId, January(day), sets));

        /// <summary>As cargas de cada exercício, que identificam de qual sessão as séries vieram.</summary>
        private static async Task<Dictionary<long, decimal[]>> WeightsAsync(HttpClient client, long workoutId) =>
            (await client.GetJsonAsync(Url(workoutId))).EnumerateArray().ToDictionary(
                e => e.GetProperty("exerciseId").GetInt64(),
                e => e.Array("sets").Select(s => s.Decimal("weight")).ToArray());

        [Fact]
        public async Task Get_ShouldReturnEmptyList_WhenWorkoutWasNeverDone()
        {
            var client = await fixture.CreateUserClientAsync();

            Assert.Empty(await WeightsAsync(client, await CreateWorkoutAsync(client)));
        }

        [Fact]
        public async Task Get_ShouldUseLastSessionOfEachExercise()
        {
            var client = await fixture.CreateUserClientAsync();
            var workoutId = await CreateWorkoutAsync(client);
            // Enviadas fora de ordem, como no app offline: vale a data do treino, não a do envio.
            await AddSessionAsync(client, workoutId, 7, Kg(65));
            await AddSessionAsync(client, workoutId, 5, Kg(50), Kg(20, 8, PullUpId));
            await AddSessionAsync(client, workoutId, 6, Kg(60), Kg(25, 8, PullUpId), Kg(26, 8, PullUpId));

            var weights = await WeightsAsync(client, workoutId);

            Assert.Equal(2, weights.Count);
            Assert.Equal([65m], weights[BenchPressId]);
            Assert.Equal([25m, 26m], weights[PullUpId]);
        }

        [Fact]
        public async Task Get_ShouldNumberSetsWithinEachType()
        {
            var client = await fixture.CreateUserClientAsync();
            var workoutId = await CreateWorkoutAsync(client);
            await AddSessionAsync(client, workoutId, 5,
                Lb(45, 6) with { CompletedAt = January(5, 10, 20), Observations = "Última" },
                Kg(20, 15) with { CompletedAt = January(5, 10, 1), SetType = "WarmUp" },
                Plate(9, 8) with { CompletedAt = January(5, 10, 10) });

            var exercise = Assert.Single((await client.GetJsonAsync(Url(workoutId))).EnumerateArray());
            var sets = exercise.Array("sets").ToLookup(s => s.Text("setType"));

            static (int, decimal, string?, int, string?) Describe(JsonElement s) =>
                (s.Number("setNumber"), s.Decimal("weight"), s.Text("weightType"), s.Number("reps"), s.Text("observations"));
            Assert.Equal([(1, 20m, "Kg", 15, null)], sets["WarmUp"].Select(Describe));
            Assert.Equal([(1, 9m, "Plate", 8, null), (2, 45m, "Lb", 6, "Última")], sets["Working"].Select(Describe));
        }

        [Fact]
        public async Task Get_ShouldIgnoreOtherWorkoutsAndOtherUsers()
        {
            var client = await fixture.CreateUserClientAsync();
            var other = await fixture.CreateUserClientAsync();
            var workoutId = await CreateWorkoutAsync(client);
            await AddSessionAsync(client, workoutId, 5, Kg(60));
            await AddSessionAsync(client, await CreateWorkoutAsync(client), 6, Kg(70), Kg(30, 8, PullUpId));
            await AddSessionAsync(other, await CreateWorkoutAsync(other), 7, Kg(80));

            var weights = await WeightsAsync(client, workoutId);

            Assert.Equal([60m], Assert.Single(weights).Value);
        }

        [Fact]
        public async Task Get_ShouldReturn404_WhenWorkoutIsMissingOrBelongsToAnotherUser()
        {
            var owner = await fixture.CreateUserClientAsync();
            var other = await fixture.CreateUserClientAsync();
            var workoutId = await CreateWorkoutAsync(owner);
            await AddSessionAsync(owner, workoutId, 5, Kg(60));

            await (await owner.GetAsync(Url(long.MaxValue))).ReadJsonAsync(HttpStatusCode.NotFound);
            await (await other.GetAsync(Url(workoutId))).ReadJsonAsync(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task Get_ShouldKeepHistory_WhenWorkoutIsEditedAndArchived()
        {
            var client = await fixture.CreateUserClientAsync();
            var workoutId = await CreateWorkoutAsync(client);
            await AddSessionAsync(client, workoutId, 5, Kg(60));

            await client.PutJsonAsync($"/api/workouts/{workoutId}", Workout("Editada", Exercise(BenchPressId, 45)));
            Assert.Equal([60m], (await WeightsAsync(client, workoutId))[BenchPressId]);

            await client.PostJsonAsync($"/api/workouts/{workoutId}/archive", new { }, HttpStatusCode.OK);
            Assert.Equal([60m], (await WeightsAsync(client, workoutId))[BenchPressId]);
        }
    }
}
