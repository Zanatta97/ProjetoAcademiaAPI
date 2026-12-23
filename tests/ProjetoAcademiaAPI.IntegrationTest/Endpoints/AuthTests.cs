using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using ProjetoAcademiaAPI.Domain.Common;
using ProjetoAcademiaAPI.IntegrationTest.Infrastructure;

namespace ProjetoAcademiaAPI.IntegrationTest.Endpoints
{
    [Collection(ApiCollection.Name)]
    public sealed class AuthTests(ApiFixture fixture)
    {
        [Fact]
        public async Task Health_ShouldBeAnonymous()
        {
            var response = await fixture.CreateAnonymousClient().GetAsync("/health");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task Login_ShouldReturnUsableToken_WhenUserIsRegistered()
        {
            var email = ApiFixture.NewEmail();
            await fixture.RegisterAsync(email);
            // Cliente sem token: o RequireAuthorization dos controllers não pode alcançar o login.
            var client = fixture.CreateAnonymousClient();

            var tokens = await client.PostJsonAsync(
                "/api/auth/login", new { email, password = ApiFixture.Password }, HttpStatusCode.OK);

            Assert.Equal("Bearer", tokens.Text("tokenType"));
            Assert.Equal(HttpStatusCode.OK, await GetProfileStatusAsync(client, tokens.Text("accessToken")));
        }

        [Fact]
        public async Task Refresh_ShouldReturnUsableToken()
        {
            var email = ApiFixture.NewEmail();
            await fixture.RegisterAsync(email);
            var client = fixture.CreateAnonymousClient();
            var login = await client.PostJsonAsync(
                "/api/auth/login", new { email, password = ApiFixture.Password }, HttpStatusCode.OK);

            var refreshed = await client.PostJsonAsync(
                "/api/auth/refresh", new { refreshToken = login.Text("refreshToken") }, HttpStatusCode.OK);

            Assert.Equal(HttpStatusCode.OK, await GetProfileStatusAsync(client, refreshed.Text("accessToken")));
        }

        [Fact]
        public async Task Refresh_ShouldReturn401_WhenTokenIsInvalid()
        {
            var response = await fixture.CreateAnonymousClient()
                .PostAsJsonAsync("/api/auth/refresh", new { refreshToken = "invalido" });

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task Login_ShouldReturn401_WhenPasswordIsWrong()
        {
            var email = ApiFixture.NewEmail();
            await fixture.RegisterAsync(email);

            await fixture.CreateAnonymousClient().PostJsonAsync(
                "/api/auth/login", new { email, password = "senha-errada" }, HttpStatusCode.Unauthorized);
        }

        [Theory]
        [InlineData("1234567", HttpStatusCode.BadRequest)]
        [InlineData("12345678", HttpStatusCode.OK)] // 8 caracteres bastam: não há exigência de complexidade
        public async Task Register_ShouldOnlyRequireEightCharacters(string password, HttpStatusCode expected)
        {
            var response = await fixture.CreateAnonymousClient()
                .PostAsJsonAsync("/api/auth/register", new { email = ApiFixture.NewEmail(), password });

            Assert.Equal(expected, response.StatusCode);
        }

        [Fact]
        public async Task Register_ShouldReturn400_WhenEmailIsAlreadyUsed()
        {
            var email = ApiFixture.NewEmail();
            await fixture.RegisterAsync(email);

            var problem = await fixture.CreateAnonymousClient().PostJsonAsync(
                "/api/auth/register", new { email = email.ToUpperInvariant(), password = ApiFixture.Password }, HttpStatusCode.BadRequest);

            Assert.NotEmpty(problem.ErrorsOf("DuplicateEmail"));
        }

        [Fact]
        public async Task Register_ShouldExplainErrorInPortuguese()
        {
            var problem = await fixture.CreateAnonymousClient().PostJsonAsync(
                "/api/auth/register", new { email = ApiFixture.NewEmail(), password = "1234567" }, HttpStatusCode.BadRequest);

            Assert.Equal([Messages.IdentityPasswordTooShort(8)], problem.ErrorsOf("PasswordTooShort"));
        }

        [Fact]
        public async Task Register_ShouldKeepIdentityCodesAsKeys()
        {
            var email = ApiFixture.NewEmail();
            await fixture.RegisterAsync(email);
            var client = fixture.CreateAnonymousClient();

            var duplicate = await client.PostJsonAsync(
                "/api/auth/register", new { email, password = ApiFixture.Password }, HttpStatusCode.BadRequest);
            var invalid = await client.PostJsonAsync(
                "/api/auth/register", new { email = "sem-arroba", password = ApiFixture.Password }, HttpStatusCode.BadRequest);

            Assert.Equal([Messages.IdentityDuplicateEmail(email)], duplicate.ErrorsOf("DuplicateEmail"));
            Assert.Equal([Messages.IdentityDuplicateUserName(email)], duplicate.ErrorsOf("DuplicateUserName"));
            Assert.Equal([Messages.IdentityInvalidEmail("sem-arroba")], invalid.ErrorsOf("InvalidEmail"));
        }

        [Theory]
        [InlineData("/api/profile")]
        [InlineData("/api/weight-entries")]
        [InlineData("/api/exercises")]
        [InlineData("/api/workouts")]
        [InlineData("/api/workout-sessions")]
        [InlineData("/api/cardio-sessions")]
        [InlineData("/api/dashboard/weekly")]
        [InlineData("/api/admin/logs")]
        public async Task Controllers_ShouldReturn401_WithoutValidToken(string url)
        {
            var client = fixture.CreateAnonymousClient();
            Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync(url)).StatusCode);

            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "invalido");
            Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync(url)).StatusCode);
        }

        private static async Task<HttpStatusCode> GetProfileStatusAsync(HttpClient client, string? accessToken)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, "/api/profile");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            return (await client.SendAsync(request)).StatusCode;
        }
    }
}
