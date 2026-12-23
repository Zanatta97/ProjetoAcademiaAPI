using System.Net;
using System.Net.Http.Json;
using ProjetoAcademiaAPI.IntegrationTest.Infrastructure;

namespace ProjetoAcademiaAPI.IntegrationTest.Endpoints
{
    [Collection(ApiCollection.Name)]
    public sealed class RateLimitTests(ApiFixture fixture)
    {
        private const int Limit = 2;

        private static Task<HttpResponseMessage> TryLoginAsync(HttpClient client) =>
            client.PostAsJsonAsync("/api/auth/login", new { email = ApiFixture.NewEmail(), password = "qualquer-uma" });

        [Fact]
        public async Task Auth_ShouldReturn429_WhenLimitIsExceeded()
        {
            // API separada: o limitador guarda a contagem em memória e afetaria os outros testes.
            await using var factory = fixture.CreateFactory(ApiFactory.AuthLimit(Limit));
            var client = factory.CreateClient();

            for (var i = 0; i < Limit; i++)
                Assert.Equal(HttpStatusCode.Unauthorized, (await TryLoginAsync(client)).StatusCode);

            var rejected = await TryLoginAsync(client);
            var problem = await rejected.ReadJsonAsync(HttpStatusCode.TooManyRequests);

            Assert.Equal("Muitas tentativas.", problem.Text("title"));
            Assert.False(string.IsNullOrEmpty(problem.Text("traceId")));
            Assert.InRange(rejected.Headers.RetryAfter!.Delta!.Value.TotalSeconds, 0, 60);
            // O limite é só de /api/auth: o resto da API continua respondendo.
            Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/profile")).StatusCode);
        }

        [Fact(Skip = "Bug: a API lê RateLimit:Auth, mas appsettings e Planejamento usam RateLimiting:Auth")]
        public async Task Auth_ShouldUseLimitFromDocumentedSection()
        {
            await using var factory = fixture.CreateFactory(ApiFactory.AuthLimit(Limit, "RateLimiting:Auth"));
            var client = factory.CreateClient();

            for (var i = 0; i < Limit; i++)
                await TryLoginAsync(client);

            Assert.Equal(HttpStatusCode.TooManyRequests, (await TryLoginAsync(client)).StatusCode);
        }
    }
}
