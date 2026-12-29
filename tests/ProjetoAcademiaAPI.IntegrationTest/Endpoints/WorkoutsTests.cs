using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using ProjetoAcademiaAPI.Domain.Common;
using ProjetoAcademiaAPI.IntegrationTest.Infrastructure;
using static ProjetoAcademiaAPI.IntegrationTest.Infrastructure.WorkoutPayloads;

namespace ProjetoAcademiaAPI.IntegrationTest.Endpoints
{
    [Collection(ApiCollection.Name)]
    public sealed class WorkoutsTests(ApiFixture fixture)
    {
        private const string Url = "/api/workouts";

        private static JsonElement[] ExercisesOf(JsonElement workout) =>
            [.. workout.GetProperty("exercises").EnumerateArray()];

        private static long[] ExerciseIdsOf(JsonElement workout) =>
            [.. ExercisesOf(workout).Select(e => e.GetProperty("exerciseId").GetInt64())];

        private static async Task<string[]> ListNamesAsync(HttpClient client, string query = "") =>
            [.. (await client.GetJsonAsync($"{Url}{query}")).EnumerateArray().Select(w => w.Text("name")!)];

        [Fact]
        public async Task Create_ShouldReturnWorkoutThatCanBeRead()
        {
            var client = await fixture.CreateUserClientAsync();
            var body = Workout("Treino A",
                Exercise(PullUpId, 120,
                    PlannedSet("WarmUp", 1, 15),
                    PlannedSet("Working", 3, 6, 8),
                    PlannedSet("Drop", 1, 10, dropTargetReps: [10, 8])),
                Exercise(BenchPressId, null));

            var response = await client.PostAsJsonAsync(Url, body);
            var created = await response.ReadJsonAsync(HttpStatusCode.Created);
            var read = await client.GetJsonAsync(response.Headers.Location!.PathAndQuery);

            Assert.Equal(created.Id(), read.Id());
            Assert.Equal("Monday, Thursday", read.Text("daysOfWeek")); // flags como texto
            Assert.Equal([PullUpId, BenchPressId], ExerciseIdsOf(read));
            Assert.Equal(BenchPressName, ExercisesOf(read)[1].Text("exerciseName"));
            Assert.Equal(JsonValueKind.Null, ExercisesOf(read)[1].GetProperty("restSeconds").ValueKind);

            var sets = ExercisesOf(read)[0].GetProperty("plannedSets").EnumerateArray().ToArray();
            Assert.Equal(["WarmUp", "Working", "Drop"], sets.Select(s => s.Text("setType")));
            Assert.Equal((6, 8), (sets[1].Number("targetRepsMin"), sets[1].Number("targetRepsMax")));
            Assert.Equal([10, 8], sets[2].GetProperty("dropTargetReps").EnumerateArray().Select(r => r.GetInt32()));
        }

        [Fact]
        public async Task Update_ShouldReplaceWholeWorkout()
        {
            var client = await fixture.CreateUserClientAsync();
            var id = (await client.PostJsonAsync(Url, Workout("Antes", Exercise(1), Exercise(2), Exercise(3)))).Id();

            await client.PutJsonAsync($"{Url}/{id}", Workout("Depois", Exercise(3, 45), Exercise(PullUpId)));
            var read = await client.GetJsonAsync($"{Url}/{id}");

            Assert.Equal("Depois", read.Text("name"));
            Assert.Equal([3, PullUpId], ExerciseIdsOf(read));
            Assert.Equal([1, 2], ExercisesOf(read).Select(e => e.Number("order")));
            Assert.Equal(45, ExercisesOf(read)[0].Number("restSeconds"));
            Assert.All(ExercisesOf(read), e => Assert.Equal(1, e.GetProperty("plannedSets").GetArrayLength()));
        }

        [Fact]
        public async Task Update_ShouldKeepWorkout_WhenExerciseDoesNotExist()
        {
            var client = await fixture.CreateUserClientAsync();
            var id = (await client.PostJsonAsync(Url, Workout("Intacta", Exercise(1)))).Id();

            await client.PutJsonAsync($"{Url}/{id}", Workout("Outra", Exercise(long.MaxValue)), HttpStatusCode.NotFound);
            var read = await client.GetJsonAsync($"{Url}/{id}");

            Assert.Equal("Intacta", read.Text("name"));
            Assert.Equal([1], ExerciseIdsOf(read));
        }

        [Fact]
        public async Task Archive_ShouldHideWorkoutFromDefaultList_UntilUnarchived()
        {
            var client = await fixture.CreateUserClientAsync();
            var id = (await client.PostJsonAsync(Url, Workout("B", Exercise(1)))).Id();
            await client.PostJsonAsync(Url, Workout("A", Exercise(1)));

            await client.PostJsonAsync($"{Url}/{id}/archive", new { }, HttpStatusCode.OK);
            Assert.Equal(["A"], await ListNamesAsync(client));
            Assert.Equal(["A", "B"], await ListNamesAsync(client, "?includeArchived=true"));

            await client.PostJsonAsync($"{Url}/{id}/unarchive", new { }, HttpStatusCode.OK);
            Assert.Equal(["A", "B"], await ListNamesAsync(client));
        }

        [Fact]
        public async Task Workout_ShouldBeInvisibleToOtherUsers()
        {
            var owner = await fixture.CreateUserClientAsync();
            var other = await fixture.CreateUserClientAsync();
            var url = $"{Url}/{(await owner.PostJsonAsync(Url, Workout("Privada", Exercise(1)))).Id()}";

            await (await other.GetAsync(url)).ReadJsonAsync(HttpStatusCode.NotFound);
            await other.PutJsonAsync(url, Workout("Invadida", Exercise(2)), HttpStatusCode.NotFound);
            await other.PostJsonAsync($"{url}/archive", new { }, HttpStatusCode.NotFound);
            await other.PostJsonAsync($"{url}/unarchive", new { }, HttpStatusCode.NotFound);
            Assert.Empty(await ListNamesAsync(other, "?includeArchived=true"));
            Assert.Equal(["Privada"], await ListNamesAsync(owner));
        }

        [Fact]
        public async Task Create_ShouldReturn404_WhenExerciseBelongsToAnotherUser()
        {
            var owner = await fixture.CreateUserClientAsync();
            var other = await fixture.CreateUserClientAsync();
            var exerciseId = (await owner.PostJsonAsync("/api/exercises", new { name = "Particular", muscleGroup = "Back" })).Id();

            await other.PostJsonAsync(Url, Workout("Com exercício alheio", Exercise(exerciseId)), HttpStatusCode.NotFound);

            Assert.Empty(await ListNamesAsync(other));
        }

        [Fact]
        public async Task ExerciseObservations_ShouldBeSavedAndReplacedByUpdate()
        {
            var client = await fixture.CreateUserClientAsync();
            var longest = new string('a', 500);
            var url = $"{Url}/{(await client.PostJsonAsync(Url, Workout("Treino",
                ExerciseWithObservations(1, longest), ExerciseWithObservations(2, null)))).Id()}";

            var created = ExercisesOf(await client.GetJsonAsync(url));
            Assert.Equal([longest, null], created.Select(e => e.Text("observations")));

            await client.PutJsonAsync(url, Workout("Treino", ExerciseWithObservations(1, "Banco no 3"), Exercise(2)));
            Assert.Equal(["Banco no 3", null], ExercisesOf(await client.GetJsonAsync(url)).Select(e => e.Text("observations")));

            // O PUT substitui a ficha: corpo sem o campo apaga o que havia.
            await client.PutJsonAsync(url, Workout("Treino", Exercise(1), Exercise(2)));
            Assert.All(ExercisesOf(await client.GetJsonAsync(url)), e => Assert.True(e.IsNull("observations")));
        }

        [Fact]
        public async Task ExerciseObservations_ShouldBeRejected_WhenTooLong()
        {
            var client = await fixture.CreateUserClientAsync();

            var problem = await client.PostJsonAsync(Url,
                Workout("Treino", ExerciseWithObservations(1, new string('a', 501))), HttpStatusCode.BadRequest);

            Assert.Equal(["As observações devem ter no máximo 500 caracteres."], problem.ErrorsOf("Exercises[0].Observations"));
            Assert.Empty(await ListNamesAsync(client));
        }

        [Fact]
        public async Task Create_ShouldReturn400_WhenListHasNullItem()
        {
            var client = await fixture.CreateUserClientAsync();

            var nullExercise = await client.PostJsonAsync(Url, Workout("Exercício nulo", [null!]), HttpStatusCode.BadRequest);
            var nullSet = await client.PostJsonAsync(Url, Workout("Série nula", Exercise(1, 90, [null!])), HttpStatusCode.BadRequest);

            AssertNullItemErrors(nullExercise, nullSet);
        }

        [Fact]
        public async Task Update_ShouldReturn400AndKeepWorkout_WhenListHasNullItem()
        {
            var client = await fixture.CreateUserClientAsync();
            var url = $"{Url}/{(await client.PostJsonAsync(Url, Workout("Intacta", Exercise(1)))).Id()}";

            var nullExercise = await client.PutJsonAsync(url, Workout("Exercício nulo", [null!]), HttpStatusCode.BadRequest);
            var nullSet = await client.PutJsonAsync(url, Workout("Série nula", Exercise(1, 90, [null!])), HttpStatusCode.BadRequest);

            AssertNullItemErrors(nullExercise, nullSet);
            Assert.Equal("Intacta", (await client.GetJsonAsync(url)).Text("name"));
        }

        [Fact]
        public async Task Create_ShouldReturn400_WhenPlannedSetsAreMissing()
        {
            var client = await fixture.CreateUserClientAsync();

            var problem = await client.PostJsonAsync(
                Url, Workout("Sem séries", new { exerciseId = 1, restSeconds = 90 }), HttpStatusCode.BadRequest);

            Assert.Equal([Messages.ValidationWorkoutExercisePlannedSetsNull], problem.ErrorsOf("Exercises[0].PlannedSets"));
        }

        private static void AssertNullItemErrors(JsonElement nullExercise, JsonElement nullSet)
        {
            Assert.Equal([Messages.ValidationWorkoutExerciseNull], nullExercise.ErrorsOf("Exercises[0]"));
            Assert.Equal([Messages.ValidationPlannedSetNull], nullSet.ErrorsOf("Exercises[0].PlannedSets[0]"));
        }
    }
}
