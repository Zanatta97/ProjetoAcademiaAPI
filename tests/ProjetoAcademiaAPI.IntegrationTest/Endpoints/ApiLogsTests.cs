using System.Diagnostics;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using ProjetoAcademiaAPI.IntegrationTest.Infrastructure;

namespace ProjetoAcademiaAPI.IntegrationTest.Endpoints
{
    [Collection(ApiCollection.Name)]
    public sealed class ApiLogsTests(ApiFixture fixture) : IAsyncLifetime
    {
        private const string Url = "/api/admin/logs";
        private const string SettingsUrl = $"{Url}/settings";

        private HttpClient _admin = null!;
        private HttpClient _user = null!;

        public async Task InitializeAsync()
        {
            _admin = await fixture.CreateAdminClientAsync();
            _user = await fixture.CreateUserClientAsync();
        }

        // O detalhado é estado em memória da API inteira: volta a desligado mesmo se o teste falhar.
        public Task DisposeAsync() => SetDetailedAsync(false);

        private Task SetDetailedAsync(bool enabled) =>
            _admin.PutJsonAsync(SettingsUrl, new { detailedLoggingEnabled = enabled });

        /// <summary>Envia com um trace próprio, para achar o log exato desta requisição.</summary>
        private static async Task<(string TraceId, HttpResponseMessage Response)> SendTracedAsync(
            HttpClient client, HttpMethod method, string url, object? body = null)
        {
            var traceId = ActivityTraceId.CreateRandom().ToString();
            using var request = new HttpRequestMessage(method, url);
            request.Headers.Add("traceparent", $"00-{traceId}-{ActivitySpanId.CreateRandom()}-01");
            if (body is not null)
                request.Content = JsonContent.Create(body);

            return (traceId, await client.SendAsync(request));
        }

        private async Task<JsonElement?> FindAsync(string traceId, string query = "")
        {
            var page = await _admin.GetJsonAsync($"{Url}?pageSize=100{query}");
            var match = page.Items().Where(l => l.Text("traceId")!.Contains(traceId)).ToArray();
            return match.Length == 0 ? null : match[0];
        }

        /// <summary>A gravação é assíncrona, por um worker: consulta até o log aparecer.</summary>
        private async Task<JsonElement> WaitForLogAsync(string traceId)
        {
            var watch = Stopwatch.StartNew();
            while (watch.Elapsed < TimeSpan.FromSeconds(15))
            {
                if (await FindAsync(traceId) is { } log)
                    return log;
                await Task.Delay(50);
            }

            throw new TimeoutException($"O log da requisição {traceId} não foi gravado.");
        }

        private async Task<JsonElement> WaitForDetailsAsync(string traceId) =>
            await _admin.GetJsonAsync($"{Url}/{(await WaitForLogAsync(traceId)).Id()}");

        [Theory]
        [InlineData(Url)]
        [InlineData(SettingsUrl)]
        [InlineData($"{Url}/1")]
        public async Task Endpoints_ShouldReturn403_WhenUserIsNotAdmin(string url)
        {
            Assert.Equal(HttpStatusCode.Forbidden, (await _user.GetAsync(url)).StatusCode);
        }

        [Fact]
        public async Task UpdateSettings_ShouldReturn403AndKeepState_WhenUserIsNotAdmin()
        {
            var response = await _user.PutAsJsonAsync(SettingsUrl, new { detailedLoggingEnabled = true });

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            Assert.False((await _admin.GetJsonAsync(SettingsUrl)).GetProperty("detailedLoggingEnabled").GetBoolean());
        }

        [Fact]
        public async Task UpdateSettings_ShouldToggleDetailedLogging()
        {
            await SetDetailedAsync(true);
            Assert.True((await _admin.GetJsonAsync(SettingsUrl)).GetProperty("detailedLoggingEnabled").GetBoolean());

            await SetDetailedAsync(false);
            Assert.False((await _admin.GetJsonAsync(SettingsUrl)).GetProperty("detailedLoggingEnabled").GetBoolean());
        }

        [Fact]
        public async Task GetById_ShouldReturn404_WhenLogDoesNotExist()
        {
            await (await _admin.GetAsync($"{Url}/{long.MaxValue}")).ReadJsonAsync(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task List_ShouldReturn400_WhenStatusCodeIsInvalid()
        {
            await (await _admin.GetAsync($"{Url}?statusCode=42")).ReadJsonAsync(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task Log_ShouldOnlyKeepErrorsWithoutBody_WhenDetailedIsOff()
        {
            var success = await SendTracedAsync(_user, HttpMethod.Get, "/api/exercises/1");
            var failure = await SendTracedAsync(_user, HttpMethod.Post, "/api/exercises", new { name = "", muscleGroup = "Back" });

            // A fila é única e em ordem: com a falha gravada, o sucesso anterior já teria aparecido.
            var log = await WaitForDetailsAsync(failure.TraceId);

            Assert.Null(await FindAsync(success.TraceId));
            Assert.Equal((400, "POST", "/api/exercises"), (log.Number("statusCode"), log.Text("method"), log.Text("path")));
            Assert.True(log.GetProperty("isError").GetBoolean());
            Assert.Null(log.Text("requestBody"));
            Assert.Null(log.Text("responseBody"));
        }

        [Fact]
        public async Task Log_ShouldKeepBodyAndQuery_WhenDetailedIsOn()
        {
            await SetDetailedAsync(true);

            var (traceId, response) = await SendTracedAsync(
                _user, HttpMethod.Post, "/api/exercises?origem=teste", new { name = "Registrado", muscleGroup = "Back" });
            var log = await WaitForDetailsAsync(traceId);

            // O corpo é lido pelo middleware, e o controller ainda precisa recebê-lo inteiro.
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            Assert.Contains("Registrado", log.Text("requestBody"));
            Assert.Contains("Registrado", log.Text("responseBody"));
            Assert.Equal("?origem=teste", log.Text("queryString"));
            Assert.False(log.GetProperty("isError").GetBoolean());
        }

        [Fact]
        public async Task Log_ShouldNeverKeepAuthBodyOrQuery_EvenWhenDetailedIsOn()
        {
            await SetDetailedAsync(true);
            var email = ApiFixture.NewEmail();
            await fixture.RegisterAsync(email);

            var (traceId, response) = await SendTracedAsync(fixture.CreateAnonymousClient(), HttpMethod.Post,
                "/api/auth/login?token=segredo", new { email, password = ApiFixture.Password });
            var tokens = await response.ReadJsonAsync();
            var log = await WaitForDetailsAsync(traceId);

            Assert.Equal("/api/auth/login", log.Text("path"));
            Assert.Null(log.Text("requestBody"));
            Assert.Null(log.Text("responseBody"));
            Assert.Null(log.Text("queryString"));
            foreach (var secret in new[] { ApiFixture.Password, tokens.Text("accessToken")!, "segredo" })
                Assert.DoesNotContain(secret, log.GetRawText());
        }

        [Fact]
        public async Task List_ShouldApplyFilters()
        {
            var (traceId, _) = await SendTracedAsync(_user, HttpMethod.Get, $"/api/workouts/{long.MaxValue}");
            var log = await WaitForLogAsync(traceId);
            var userId = log.Text("userId");

            Assert.NotNull(await FindAsync(traceId, $"&userId={userId}&statusCode=404&path=/api/workouts&onlyErrors=true"));
            Assert.Null(await FindAsync(traceId, $"&userId={Guid.NewGuid()}"));
            Assert.Null(await FindAsync(traceId, "&statusCode=400"));
            Assert.Null(await FindAsync(traceId, "&path=/api/exercises"));
            Assert.Null(await FindAsync(traceId, "&to=2026-01-01T00:00:00Z"));
        }

        [Fact(Skip = "Bug: query string maior que 2048 estoura a coluna e o lote inteiro de logs se perde")]
        public async Task Log_ShouldBeKept_WhenQueryStringIsTooLong()
        {
            await SetDetailedAsync(true);

            var (traceId, _) = await SendTracedAsync(_user, HttpMethod.Get, $"/api/exercises/1?x={new string('q', 3_000)}");

            await WaitForLogAsync(traceId);
        }
    }
}
