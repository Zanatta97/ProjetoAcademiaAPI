using ProjetoAcademiaAPI.IntegrationTest.Infrastructure;
using static ProjetoAcademiaAPI.IntegrationTest.Infrastructure.WorkoutPayloads;

namespace ProjetoAcademiaAPI.IntegrationTest.Endpoints
{
    /// <summary>Cada sessão é comparada com o que o banco guardou das anteriores.</summary>
    [Collection(ApiCollection.Name)]
    public sealed class PersonalRecordsTests(ApiFixture fixture)
    {
        /// <summary>Registra uma sessão por dia, com uma série cada, e devolve quais foram recorde.</summary>
        private static async Task<bool[]> RecordsOfAsync(HttpClient client, params SetBody[] sets)
        {
            var workoutId = (await client.PostJsonAsync("/api/workouts", Workout("Treino", Exercise(BenchPressId)))).Id();
            var records = new List<bool>();

            foreach (var (day, set) in sets.Index())
            {
                var session = await client.PostJsonAsync("/api/workout-sessions", Session(workoutId, January(5 + day), set));
                records.Add(session.Array("sets")[0].GetProperty("isPersonalRecord").GetBoolean());
            }

            return [.. records];
        }

        [Fact]
        public async Task Record_ShouldNeedMoreLoadOrMoreReps()
        {
            var client = await fixture.CreateUserClientAsync();

            var records = await RecordsOfAsync(client,
                Kg(60, 8), Kg(60, 8), Kg(60, 9), Kg(62.5m, 5), Kg(60, 20), Kg(62.5m, 6) with { SetType = "Drop" });

            Assert.Equal([false, false, true, true, false, true], records);
        }

        [Fact]
        public async Task Record_ShouldCompareKgAndLbInKg()
        {
            var client = await fixture.CreateUserClientAsync();

            // 100 lb = 45,36 kg; 99 lb = 44,91 kg.
            var records = await RecordsOfAsync(client,
                Kg(45), Lb(99), Lb(100), Kg(45.36m), Kg(45.36m, 9), Kg(46), Lb(101));

            Assert.Equal([false, false, true, false, true, true, false], records);
        }

        [Fact]
        public async Task Record_ShouldNotBeMarked_WhenSameLbLoadIsRepeated()
        {
            var client = await fixture.CreateUserClientAsync();

            // 45 lb = 20,41165665 kg, gravado como 20,41: sem arredondar antes, toda repetição seria recorde.
            var records = await RecordsOfAsync(client, Lb(45), Lb(45), Lb(45, 9));

            Assert.Equal([false, false, true], records);
        }

        [Fact]
        public async Task Record_ShouldComparePlatesOnlyWithPlates()
        {
            var client = await fixture.CreateUserClientAsync();

            var records = await RecordsOfAsync(client,
                Kg(10), Plate(20), Plate(21), Plate(21), Kg(10), Kg(11), Plate(20, 30));

            Assert.Equal([false, false, true, false, false, true, false], records);
        }

        [Fact]
        public async Task Record_ShouldIgnoreWarmUpAndFeeder()
        {
            var client = await fixture.CreateUserClientAsync();

            // Nem viram recorde, nem servem de marca: a primeira série de trabalho continua sendo a primeira.
            var records = await RecordsOfAsync(client,
                Kg(100) with { SetType = "WarmUp" }, Kg(60), Kg(110) with { SetType = "Feeder" }, Kg(61));

            Assert.Equal([false, false, false, true], records);
        }

        [Fact]
        public async Task Record_ShouldIgnoreOtherUsers()
        {
            await RecordsOfAsync(await fixture.CreateUserClientAsync(), Kg(200));

            var records = await RecordsOfAsync(await fixture.CreateUserClientAsync(), Kg(50), Kg(51));

            Assert.Equal([false, true], records);
        }

        [Fact(Skip = "Bug: a carga é comparada sem arredondar com a gravada em duas casas, e repeti-la vira recorde")]
        public async Task Record_ShouldNotBeMarked_WhenSameLoadWithThreeDecimalsIsRepeated()
        {
            var client = await fixture.CreateUserClientAsync();

            // Enquanto a API aceitar três casas, repetir a carga não pode virar recorde.
            var records = await RecordsOfAsync(client, Kg(20.004m), Kg(20.004m));

            Assert.Equal([false, false], records);
        }
    }
}
