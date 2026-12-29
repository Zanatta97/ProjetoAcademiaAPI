using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using ProjetoAcademiaAPI.Domain.Common;
using ProjetoAcademiaAPI.IntegrationTest.Infrastructure;
using static ProjetoAcademiaAPI.IntegrationTest.Infrastructure.WorkoutPayloads;

namespace ProjetoAcademiaAPI.IntegrationTest.Endpoints
{
    [Collection(ApiCollection.Name)]
    public sealed class WorkoutSessionsTests(ApiFixture fixture)
    {
        private const string Url = "/api/workout-sessions";

        private static readonly DateTimeOffset Start = January(5);

        private async Task<(HttpClient Client, long WorkoutId)> CreateUserWithWorkoutAsync()
        {
            var client = await fixture.CreateUserClientAsync();
            var workout = await client.PostJsonAsync("/api/workouts", Workout("Treino", Exercise(BenchPressId), Exercise(PullUpId)));
            return (client, workout.Id());
        }

        private static async Task AssertNothingSavedAsync(HttpClient client) =>
            Assert.Equal(0, (await client.GetJsonAsync(Url)).Number("totalCount"));

        [Fact]
        public async Task Create_ShouldReturnSessionThatCanBeRead()
        {
            var (client, workoutId) = await CreateUserWithWorkoutAsync();
            var body = Session(workoutId, Start,
                Kg(20, 15) with { SetType = "WarmUp" },
                Kg(60.5m, 8) with { Observations = "Pegada fechada" },
                Lb(45, 10),
                Plate(12, 10, PullUpId) with { SetType = "Drop" }) with { Observations = "Bom treino" };

            var response = await client.PostAsJsonAsync(Url, body);
            var created = await response.ReadJsonAsync(HttpStatusCode.Created);
            var read = await client.GetJsonAsync(response.Headers.Location!.PathAndQuery);

            Assert.Equal(created.Id(), read.Id());
            Assert.Equal(body.ClientId, read.GetProperty("clientId").GetGuid());
            Assert.Equal(workoutId, read.GetProperty("workoutId").GetInt64());
            Assert.Equal(Start, read.GetProperty("startedAt").GetDateTimeOffset());
            Assert.Equal(45 * 60, read.Number("durationSeconds"));
            Assert.Equal("Bom treino", read.Text("observations"));
            // 60,5 x 8 + 20,41 x 10 + (12 placas x 5 kg) x 10. O aquecimento não entra.
            Assert.Equal(1288.10m, read.Decimal("totalVolumeKg"));

            foreach (var sets in new[] { created.Array("sets"), read.Array("sets") })
            {
                Assert.Equal([1, 2, 3, 4], sets.Select(s => s.Number("order")));
                Assert.Equal(["WarmUp", "Working", "Working", "Drop"], sets.Select(s => s.Text("setType")));
                Assert.Equal([20m, 60.5m, 45m, 12m], sets.Select(s => s.Decimal("weight")));
                Assert.Equal(["Kg", "Kg", "Lb", "Plate"], sets.Select(s => s.Text("weightType")));
                Assert.Equal([20m, 60.5m, 20.41m], sets.Take(3).Select(s => s.Decimal("weightKg")));
                Assert.True(sets[3].IsNull("weightKg"));
                Assert.Equal([null, "Pegada fechada", null, null], sets.Select(s => s.Text("observations")));
            }
        }

        [Fact]
        public async Task Create_ShouldNumberSetsByCompletion_WhenAppSendsThemOutOfOrder()
        {
            var (client, workoutId) = await CreateUserWithWorkoutAsync();
            var body = Session(workoutId, Start,
                Kg(70) with { CompletedAt = Start.AddMinutes(20) },
                Kg(60) with { CompletedAt = Start.AddMinutes(10) });

            var id = (await client.PostJsonAsync(Url, body)).Id();
            var read = await client.GetJsonAsync($"{Url}/{id}");

            Assert.Equal([(1, 60m), (2, 70m)], read.Array("sets").Select(s => (s.Number("order"), s.Decimal("weight"))));
        }

        [Fact]
        public async Task Create_ShouldReturn400_WhenAppStillSendsOnlyWeightKg()
        {
            var (client, workoutId) = await CreateUserWithWorkoutAsync();
            var oldSet = new { exerciseId = BenchPressId, setType = "Working", weightKg = 60, reps = 8, completedAt = Start.AddMinutes(1) };

            var problem = await client.PostJsonAsync(
                Url, Session(workoutId, Start) with { Sets = [oldSet] }, HttpStatusCode.BadRequest);

            Assert.Equal([Messages.ValidationSessionSetWeightEmpty], problem.ErrorsOf("Sets[0].Weight"));
            Assert.Equal([Messages.ValidationSessionSetWeightTypeInvalid], problem.ErrorsOf("Sets[0].WeightType"));
            await AssertNothingSavedAsync(client);
        }

        [Fact]
        public async Task Create_ShouldReturn400_WhenAnyValueIsInvalid()
        {
            var (client, workoutId) = await CreateUserWithWorkoutAsync();
            var valid = Session(workoutId, Start, Kg(60));
            SessionBody WithSet(SetBody set) => Session(workoutId, Start, set);

            (string Field, SessionBody Body)[] cases =
            [
                ("ClientId", valid with { ClientId = Guid.Empty }),
                ("WorkoutId", valid with { WorkoutId = 0 }),
                ("StartedAt", valid with { StartedAt = DateTimeOffset.UtcNow.AddDays(1), FinishedAt = DateTimeOffset.UtcNow.AddDays(2) }),
                ("FinishedAt", valid with { FinishedAt = Start.AddMinutes(-1) }),
                ("Observations", valid with { Observations = new string('a', 501) }),
                ("Sets", valid with { Sets = [] }),
                ("Sets[0]", WithSet(Kg(60) with { CompletedAt = Start.AddHours(2) })),
                ("Sets[0].ExerciseId", WithSet(Kg(60, exerciseId: 0))),
                ("Sets[0].PlannedSetId", WithSet(Kg(60) with { PlannedSetId = 0 })),
                ("Sets[0].SetType", WithSet(Kg(60) with { SetType = 99 })),
                ("Sets[0].Weight", WithSet(Kg(-1))),
                ("Sets[0].WeightType", WithSet(Kg(60) with { WeightType = 99 })),
                ("Sets[0].Reps", WithSet(Kg(60, 0))),
                ("Sets[0].Observations", WithSet(Kg(60) with { Observations = new string('a', 501) }))
            ];

            foreach (var (field, body) in cases)
            {
                var problem = await client.PostJsonAsync(Url, body, HttpStatusCode.BadRequest);
                Assert.True(problem.ErrorsOf(field).Length > 0, $"{field}: {problem}");
            }

            await AssertNothingSavedAsync(client);
        }

        [Fact]
        public async Task Create_ShouldReturn400_WhenEnumTextDoesNotExist()
        {
            var (client, workoutId) = await CreateUserWithWorkoutAsync();

            await client.PostJsonAsync(Url, Session(workoutId, Start, Kg(60) with { WeightType = "Stone" }), HttpStatusCode.BadRequest);
            await client.PostJsonAsync(Url, Session(workoutId, Start, Kg(60) with { SetType = "Rest" }), HttpStatusCode.BadRequest);

            await AssertNothingSavedAsync(client);
        }

        [Fact]
        public async Task Create_ShouldAcceptLimits()
        {
            var (client, workoutId) = await CreateUserWithWorkoutAsync();
            var observations = new string('a', 500);
            var body = Session(workoutId, Start,
                Kg(0) with { CompletedAt = Start },
                Kg(9999.99m, 1) with { Observations = observations, CompletedAt = Start.AddMinutes(45) });

            var id = (await client.PostJsonAsync(Url, body with { Observations = observations })).Id();
            var read = await client.GetJsonAsync($"{Url}/{id}");

            Assert.Equal(observations, read.Text("observations"));
            Assert.Equal([0m, 9999.99m], read.Array("sets").Select(s => s.Decimal("weight")));
            Assert.Equal(observations, read.Array("sets")[1].Text("observations"));
        }

        [Fact]
        public async Task Create_ShouldReturnSameSession_WhenAppResendsIt()
        {
            var (client, workoutId) = await CreateUserWithWorkoutAsync();
            var body = Session(workoutId, Start, Kg(60), Kg(70));

            var first = await client.PostJsonAsync(Url, body);
            var second = await client.PostJsonAsync(Url, body);

            Assert.Equal(first.Id(), second.Id());
            // O reenvio devolve o recorde calculado no primeiro envio, sem comparar a sessão com ela mesma.
            Assert.Equal(
                first.Array("sets").Select(s => s.GetProperty("isPersonalRecord").GetBoolean()),
                second.Array("sets").Select(s => s.GetProperty("isPersonalRecord").GetBoolean()));
            Assert.Equal(1, (await client.GetJsonAsync(Url)).Number("totalCount"));
        }

        [Fact]
        public async Task Create_ShouldStoreOneSession_WhenRequestsAreSimultaneous()
        {
            var (client, workoutId) = await CreateUserWithWorkoutAsync();
            var body = Session(workoutId, Start, Kg(60), Lb(100));

            JsonElement[] responses = await Task.WhenAll(
                Enumerable.Range(0, 10).Select(_ => client.PostJsonAsync(Url, body)));

            Assert.Single(responses.Select(r => r.Id()).Distinct());
            Assert.All(responses, r => Assert.Equal(2, r.GetProperty("sets").GetArrayLength()));
            Assert.Equal(1, (await client.GetJsonAsync(Url)).Number("totalCount"));
        }

        [Fact]
        public async Task Create_ShouldAcceptSameClientId_FromDifferentUsers()
        {
            var (first, firstWorkout) = await CreateUserWithWorkoutAsync();
            var (second, secondWorkout) = await CreateUserWithWorkoutAsync();
            var body = Session(firstWorkout, Start, Kg(60));

            var firstId = (await first.PostJsonAsync(Url, body)).Id();
            var secondId = (await second.PostJsonAsync(Url, body with { WorkoutId = secondWorkout })).Id();

            Assert.NotEqual(firstId, secondId);
        }

        [Fact]
        public async Task Session_ShouldBeInvisibleToOtherUsers()
        {
            var (owner, workoutId) = await CreateUserWithWorkoutAsync();
            var other = await fixture.CreateUserClientAsync();
            var id = (await owner.PostJsonAsync(Url, Session(workoutId, Start, Kg(60)))).Id();

            await (await other.GetAsync($"{Url}/{id}")).ReadJsonAsync(HttpStatusCode.NotFound);
            await AssertNothingSavedAsync(other);
        }

        [Fact]
        public async Task List_ShouldPageFromMostRecent()
        {
            var (client, workoutId) = await CreateUserWithWorkoutAsync();
            foreach (var day in new[] { 6, 8, 7 })
                await client.PostJsonAsync(Url, Session(workoutId, January(day), Kg(60), Kg(60)));

            var first = await client.GetJsonAsync($"{Url}?page=1&pageSize=2");
            var second = await client.GetJsonAsync($"{Url}?page=2&pageSize=2");

            static int[] Days(JsonElement page) => [.. page.Items().Select(s => s.GetProperty("startedAt").GetDateTimeOffset().Day)];
            Assert.Equal([8, 7], Days(first));
            Assert.Equal([6], Days(second));
            Assert.Equal((3, 2), (first.Number("totalCount"), first.Number("totalPages")));
            Assert.All(first.Items(), s => Assert.Equal(2, s.GetProperty("sets").GetArrayLength()));
        }

        [Fact]
        public async Task Create_ShouldReturn404_WhenExerciseIsMissingOrBelongsToAnotherUser()
        {
            var (client, workoutId) = await CreateUserWithWorkoutAsync();
            var other = await fixture.CreateUserClientAsync();
            var foreignId = (await other.PostJsonAsync("/api/exercises", new { name = "Particular", muscleGroup = "Back" })).Id();

            await client.PostJsonAsync(Url, Session(workoutId, Start, Kg(60, exerciseId: long.MaxValue)), HttpStatusCode.NotFound);
            await client.PostJsonAsync(Url, Session(workoutId, Start, Kg(60, exerciseId: foreignId)), HttpStatusCode.NotFound);

            await AssertNothingSavedAsync(client);
        }

        [Fact]
        public async Task Create_ShouldReturn404_WhenWorkoutDoesNotExist()
        {
            var client = await fixture.CreateUserClientAsync();

            await client.PostJsonAsync(Url, Session(long.MaxValue, Start, Kg(60)), HttpStatusCode.NotFound);

            await AssertNothingSavedAsync(client);
        }

        [Fact]
        public async Task Create_ShouldReturn404_WhenWorkoutBelongsToAnotherUser()
        {
            var (_, foreignWorkoutId) = await CreateUserWithWorkoutAsync();
            var client = await fixture.CreateUserClientAsync();

            await client.PostJsonAsync(Url, Session(foreignWorkoutId, Start, Kg(60)), HttpStatusCode.NotFound);

            await AssertNothingSavedAsync(client);
        }

        [Fact]
        public async Task Create_ShouldReturn400_WhenSetIsNull()
        {
            var (client, workoutId) = await CreateUserWithWorkoutAsync();

            var problem = await client.PostJsonAsync(Url, Session(workoutId, Start, [null]), HttpStatusCode.BadRequest);

            Assert.Equal([Messages.ValidationSessionSetNull], problem.ErrorsOf("Sets[0]"));
            await AssertNothingSavedAsync(client);
        }

        [Fact]
        public async Task Create_ShouldReturn400_WhenWeightDoesNotFitTheColumn()
        {
            var (client, workoutId) = await CreateUserWithWorkoutAsync();

            var problem = await client.PostJsonAsync(Url, Session(workoutId, Start, Kg(10_000, 1)), HttpStatusCode.BadRequest);

            Assert.Equal([Messages.ValidationSessionSetWeightTooHigh], problem.ErrorsOf("Sets[0].Weight"));
            await AssertNothingSavedAsync(client);
        }

        [Fact]
        public async Task Create_ShouldReturn400_WhenWeightHasMoreThanTwoDecimals()
        {
            var (client, workoutId) = await CreateUserWithWorkoutAsync();

            var problem = await client.PostJsonAsync(Url, Session(workoutId, Start, Kg(20.004m)), HttpStatusCode.BadRequest);

            Assert.Equal([Messages.ValidationSessionSetWeightDecimals], problem.ErrorsOf("Sets[0].Weight"));
            await AssertNothingSavedAsync(client);
        }

        [Fact]
        public async Task Create_ShouldAcceptArchivedWorkout()
        {
            var (client, workoutId) = await CreateUserWithWorkoutAsync();
            await client.PostJsonAsync($"/api/workouts/{workoutId}/archive", new { }, HttpStatusCode.OK);

            // Sessão feita offline chega depois de a ficha ser arquivada.
            var created = await client.PostJsonAsync(Url, Session(workoutId, Start, Kg(60)));

            Assert.Equal(workoutId, created.GetProperty("workoutId").GetInt64());
        }

        [Fact]
        public async Task History_ShouldSurvive_WhenWorkoutIsEditedAndArchived()
        {
            var (client, workoutId) = await CreateUserWithWorkoutAsync();
            var workoutUrl = $"/api/workouts/{workoutId}";
            var plannedSetId = (await client.GetJsonAsync(workoutUrl)).Array("exercises")[0].Array("plannedSets")[0].Id();
            var body = Session(workoutId, Start, Kg(60) with { PlannedSetId = plannedSetId });
            var id = (await client.PostJsonAsync(Url, body)).Id();

            await client.PutJsonAsync(workoutUrl, Workout("Outra", Exercise(2)));
            await client.PostJsonAsync($"{workoutUrl}/archive", new { }, HttpStatusCode.OK);

            var set = Assert.Single((await client.GetJsonAsync($"{Url}/{id}")).Array("sets"));
            Assert.Equal(plannedSetId, set.GetProperty("plannedSetId").GetInt64());
            Assert.Equal(60m, set.Decimal("weight"));

            // Editar a ficha recria as séries planejadas: uma sessão feita offline chega com o id antigo.
            await client.PostJsonAsync(Url, body with { ClientId = Guid.NewGuid() });
            Assert.Equal(2, (await client.GetJsonAsync(Url)).Number("totalCount"));
        }
    }
}
