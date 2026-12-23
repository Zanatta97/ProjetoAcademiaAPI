using System.Net;
using System.Text.Json;
using ProjetoAcademiaAPI.IntegrationTest.Infrastructure;

namespace ProjetoAcademiaAPI.IntegrationTest.Endpoints
{
    [Collection(ApiCollection.Name)]
    public sealed class CardioSessionsTests(ApiFixture fixture)
    {
        private const string Url = "/api/cardio-sessions";

        private static object Body(Guid clientId, int day = 5) => new
        {
            clientId,
            startedAt = $"2026-01-{day:00}T07:00:00-03:00",
            finishedAt = $"2026-01-{day:00}T07:30:00-03:00"
        };

        [Fact]
        public async Task Create_ShouldKeepTheInstants()
        {
            var client = await fixture.CreateUserClientAsync();

            var id = (await client.PostJsonAsync(Url, Body(Guid.NewGuid()))).Id();
            var read = await client.GetJsonAsync($"{Url}/{id}");

            Assert.Equal(DateTimeOffset.Parse("2026-01-05T10:00:00Z"), read.GetProperty("startedAt").GetDateTimeOffset());
            Assert.Equal(DateTimeOffset.Parse("2026-01-05T10:30:00Z"), read.GetProperty("finishedAt").GetDateTimeOffset());
        }

        [Fact]
        public async Task Create_ShouldReturnSameSession_WhenAppResendsIt()
        {
            var client = await fixture.CreateUserClientAsync();
            var body = Body(Guid.NewGuid());

            var first = await client.PostJsonAsync(Url, body);
            var second = await client.PostJsonAsync(Url, body);

            Assert.Equal(first.Id(), second.Id());
            Assert.Equal(1, (await client.GetJsonAsync(Url)).Number("totalCount"));
        }

        [Fact]
        public async Task Create_ShouldStoreOneSession_WhenRequestsAreSimultaneous()
        {
            var client = await fixture.CreateUserClientAsync();
            var body = Body(Guid.NewGuid());

            JsonElement[] responses = await Task.WhenAll(
                Enumerable.Range(0, 10).Select(_ => client.PostJsonAsync(Url, body)));

            Assert.Single(responses.Select(r => r.Id()).Distinct());
            Assert.Equal(1, (await client.GetJsonAsync(Url)).Number("totalCount"));
        }

        [Fact]
        public async Task Create_ShouldAcceptSameClientId_FromDifferentUsers()
        {
            var body = Body(Guid.NewGuid());
            var first = await (await fixture.CreateUserClientAsync()).PostJsonAsync(Url, body);
            var second = await (await fixture.CreateUserClientAsync()).PostJsonAsync(Url, body);

            Assert.NotEqual(first.Id(), second.Id());
        }

        [Fact]
        public async Task Session_ShouldBeInvisibleToOtherUsers()
        {
            var owner = await fixture.CreateUserClientAsync();
            var other = await fixture.CreateUserClientAsync();
            var id = (await owner.PostJsonAsync(Url, Body(Guid.NewGuid()))).Id();

            await (await other.GetAsync($"{Url}/{id}")).ReadJsonAsync(HttpStatusCode.NotFound);
            Assert.Empty((await other.GetJsonAsync(Url)).Items());
        }

        [Fact]
        public async Task List_ShouldReturnMostRecentFirst()
        {
            var client = await fixture.CreateUserClientAsync();
            foreach (var day in new[] { 6, 8, 7 })
                await client.PostJsonAsync(Url, Body(Guid.NewGuid(), day));

            var items = (await client.GetJsonAsync(Url)).Items();

            Assert.Equal([8, 7, 6], items.Select(s => s.GetProperty("startedAt").GetDateTimeOffset().Day));
        }
    }
}
