using System.Net;
using System.Text.Json;
using ProjetoAcademiaAPI.Domain.Common;
using ProjetoAcademiaAPI.IntegrationTest.Infrastructure;

namespace ProjetoAcademiaAPI.IntegrationTest.Endpoints
{
    [Collection(ApiCollection.Name)]
    public sealed class UserProfileTests(ApiFixture fixture)
    {
        private const string Url = "/api/profile";

        private static object Body(string? name = "Ana", int? heightCm = 175) => new
        {
            name,
            heightCm,
            weeklyCardioGoalMinutes = 150,
            defaultRestTimeSeconds = 60,
            timeZone = "America/New_York"
        };

        [Fact]
        public async Task Get_ShouldReturnDefaults_WhenProfileWasNeverSaved()
        {
            var client = await fixture.CreateUserClientAsync();

            var profile = await client.GetJsonAsync(Url);

            Assert.Equal(JsonValueKind.Null, profile.GetProperty("name").ValueKind);
            Assert.Equal(JsonValueKind.Null, profile.GetProperty("heightCm").ValueKind);
            Assert.Equal(0, profile.Number("weeklyCardioGoalMinutes"));
            Assert.Equal(90, profile.Number("defaultRestTimeSeconds"));
            Assert.Equal("America/Sao_Paulo", profile.Text("timeZone"));
        }

        [Fact]
        public async Task Put_ShouldCreateAndThenUpdateOnlyOwnProfile()
        {
            var client = await fixture.CreateUserClientAsync();
            var other = await fixture.CreateUserClientAsync();

            await client.PutJsonAsync(Url, Body("Ana", 160));
            await client.PutJsonAsync(Url, Body("  Ana Maria  ", 165));
            var profile = await client.GetJsonAsync(Url);

            Assert.Equal("Ana Maria", profile.Text("name"));
            Assert.Equal(165, profile.Number("heightCm"));
            Assert.Equal(150, profile.Number("weeklyCardioGoalMinutes"));
            Assert.Equal(60, profile.Number("defaultRestTimeSeconds"));
            Assert.Equal("America/New_York", profile.Text("timeZone"));
            Assert.Equal(JsonValueKind.Null, (await other.GetJsonAsync(Url)).GetProperty("name").ValueKind);
        }

        [Fact]
        public async Task GetBmi_ShouldUseMostRecentWeight()
        {
            var client = await fixture.CreateUserClientAsync();
            await client.PutJsonAsync(Url, Body(heightCm: 175));
            // O mais recente pela data é gravado primeiro: a ordem de inserção não pode valer.
            await client.PostJsonAsync("/api/weight-entries", new { entryDate = "2026-01-20", weight = 80 });
            await client.PostJsonAsync("/api/weight-entries", new { entryDate = "2026-01-05", weight = 95 });

            var bmi = await client.GetJsonAsync($"{Url}/bmi");

            Assert.Equal("2026-01-20", bmi.Text("lastWeightDate"));
            Assert.Equal(26.12m, bmi.GetProperty("bmi").GetDecimal());
        }

        [Fact]
        public async Task GetBmi_ShouldFail_UntilProfileWeightAndHeightExist()
        {
            var client = await fixture.CreateUserClientAsync();
            var url = $"{Url}/bmi";

            await (await client.GetAsync(url)).ReadJsonAsync(HttpStatusCode.NotFound); // sem perfil

            await client.PutJsonAsync(Url, Body(heightCm: null));
            await (await client.GetAsync(url)).ReadJsonAsync(HttpStatusCode.NotFound); // sem peso

            await client.PostJsonAsync("/api/weight-entries", new { entryDate = "2026-01-05", weight = 80 });
            await (await client.GetAsync(url)).ReadJsonAsync(HttpStatusCode.BadRequest); // sem altura
        }

        [Fact]
        public async Task Put_ShouldReturn400_WhenTimeZoneIsMissing()
        {
            var client = await fixture.CreateUserClientAsync();

            var problem = await client.PutJsonAsync(
                Url, new { weeklyCardioGoalMinutes = 150, defaultRestTimeSeconds = 60 }, HttpStatusCode.BadRequest);

            Assert.Equal([Messages.TimeZoneCannotBeNullOrEmpty], problem.ErrorsOf("TimeZone"));
        }
    }
}
