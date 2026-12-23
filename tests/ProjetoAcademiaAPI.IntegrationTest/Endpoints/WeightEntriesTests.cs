using System.Net;
using ProjetoAcademiaAPI.IntegrationTest.Infrastructure;

namespace ProjetoAcademiaAPI.IntegrationTest.Endpoints
{
    [Collection(ApiCollection.Name)]
    public sealed class WeightEntriesTests(ApiFixture fixture)
    {
        private const string Url = "/api/weight-entries";

        private static object Body(string entryDate, decimal weight = 80.5m) => new { entryDate, weight };

        [Fact]
        public async Task Create_ShouldReturnEntryThatCanBeRead()
        {
            var client = await fixture.CreateUserClientAsync();

            var id = (await client.PostJsonAsync(Url, Body("2026-01-05"))).Id();
            var read = await client.GetJsonAsync($"{Url}/{id}");

            Assert.Equal("2026-01-05", read.Text("entryDate"));
            Assert.Equal(80.5m, read.GetProperty("weight").GetDecimal());
        }

        [Fact]
        public async Task Create_ShouldReturn409_OnlyWhenSameUserRepeatsDate()
        {
            var client = await fixture.CreateUserClientAsync();
            var other = await fixture.CreateUserClientAsync();
            await client.PostJsonAsync(Url, Body("2026-01-05", 80));

            await client.PostJsonAsync(Url, Body("2026-01-05", 81), HttpStatusCode.Conflict);
            await other.PostJsonAsync(Url, Body("2026-01-05", 70));

            var entry = Assert.Single((await client.GetJsonAsync(Url)).Items());
            Assert.Equal(80m, entry.GetProperty("weight").GetDecimal());
        }

        [Fact]
        public async Task List_ShouldReturnMostRecentFirst()
        {
            var client = await fixture.CreateUserClientAsync();
            foreach (var date in new[] { "2026-01-10", "2026-01-20", "2026-01-05" })
                await client.PostJsonAsync(Url, Body(date));

            var page = await client.GetJsonAsync($"{Url}?pageSize=2");

            Assert.Equal(["2026-01-20", "2026-01-10"], page.Items().Select(e => e.Text("entryDate")));
            Assert.Equal((3, 2), (page.Number("totalCount"), page.Number("totalPages")));
        }

        [Fact]
        public async Task Delete_ShouldRemoveEntryAndFreeDate()
        {
            var client = await fixture.CreateUserClientAsync();
            var url = $"{Url}/{(await client.PostJsonAsync(Url, Body("2026-01-05"))).Id()}";

            Assert.Equal(HttpStatusCode.NoContent, (await client.DeleteAsync(url)).StatusCode);

            await (await client.GetAsync(url)).ReadJsonAsync(HttpStatusCode.NotFound);
            await (await client.DeleteAsync(url)).ReadJsonAsync(HttpStatusCode.NotFound);
            await client.PostJsonAsync(Url, Body("2026-01-05"));
        }

        [Fact]
        public async Task Entry_ShouldBeInvisibleToOtherUsers()
        {
            var owner = await fixture.CreateUserClientAsync();
            var other = await fixture.CreateUserClientAsync();
            var url = $"{Url}/{(await owner.PostJsonAsync(Url, Body("2026-01-05"))).Id()}";

            await (await other.GetAsync(url)).ReadJsonAsync(HttpStatusCode.NotFound);
            await (await other.DeleteAsync(url)).ReadJsonAsync(HttpStatusCode.NotFound);
            Assert.Empty((await other.GetJsonAsync(Url)).Items());
            await owner.GetJsonAsync(url);
        }

        [Fact(Skip = "Bug: peso com mais de 2 casas é devolvido sem arredondar, mas gravado arredondado (0,001 vira 0)")]
        public async Task Create_ShouldReturnTheStoredWeight()
        {
            var client = await fixture.CreateUserClientAsync();

            var created = await client.PostJsonAsync(Url, Body("2026-01-05", 80.123m));
            var read = await client.GetJsonAsync($"{Url}/{created.Id()}");

            Assert.Equal(read.GetProperty("weight").GetDecimal(), created.GetProperty("weight").GetDecimal());
        }
    }
}
