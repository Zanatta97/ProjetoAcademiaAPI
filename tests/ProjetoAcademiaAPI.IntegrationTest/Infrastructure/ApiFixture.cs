using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ProjetoAcademiaAPI.Infra.Context;
using ProjetoAcademiaAPI.Infra.Identity;

namespace ProjetoAcademiaAPI.IntegrationTest.Infrastructure
{
    /// <summary>
    /// Uma API e um banco para a suíte inteira. O isolamento entre testes vem do usuário:
    /// cada teste cria o seu.
    /// </summary>
    public sealed class ApiFixture : IAsyncLifetime
    {
        public const string Password = "senha-de-teste";

        private readonly TestDatabase _database = new();
        private ApiFactory? _factory;

        public ApiFactory Factory => _factory ?? throw new InvalidOperationException("Fixture não inicializada.");

        public async Task InitializeAsync()
        {
            try
            {
                _factory = CreateFactory();

                await using var scope = _factory.Services.CreateAsyncScope();
                var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                // Confere o destino no DbContext que a aplicação usa, não só na string do fixture.
                TestDatabase.EnsureIsTestDatabase(context.Database.GetConnectionString());
                Assert.Equal(_database.Name, context.Database.GetDbConnection().Database);

                await context.Database.MigrateAsync();
            }
            catch
            {
                // O xUnit não garante o DisposeAsync quando a inicialização falha.
                await DisposeAsync();
                throw;
            }
        }

        public async Task DisposeAsync()
        {
            if (_factory is not null)
                await _factory.DisposeAsync();

            await _database.DropAsync();
        }

        /// <summary>Outra instância da API sobre o mesmo banco, com configuração própria.</summary>
        public ApiFactory CreateFactory(IReadOnlyDictionary<string, string>? settings = null) =>
            new(_database.ConnectionString, settings);

        public HttpClient CreateAnonymousClient() => Factory.CreateClient();

        /// <summary>Registra um usuário novo, faz login e devolve o cliente com o bearer dele.</summary>
        public async Task<HttpClient> CreateUserClientAsync()
        {
            var email = NewEmail();
            await RegisterAsync(email);
            return await LoginAsync(email);
        }

        /// <summary>A role entra no token no login, por isso é atribuída antes dele.</summary>
        public async Task<HttpClient> CreateAdminClientAsync()
        {
            var email = NewEmail();
            await RegisterAsync(email);

            await using (var scope = Factory.Services.CreateAsyncScope())
            {
                var users = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser<Guid>>>();
                var user = await users.FindByEmailAsync(email);
                var result = await users.AddToRoleAsync(user!, AppRoles.Admin);
                Assert.True(result.Succeeded);
            }

            return await LoginAsync(email);
        }

        public static string NewEmail() => $"{Guid.NewGuid():N}@teste.local";

        public async Task RegisterAsync(string email)
        {
            using var client = CreateAnonymousClient();
            var response = await client.PostAsJsonAsync("/api/auth/register", new { email, password = Password });
            response.EnsureSuccessStatusCode();
        }

        private async Task<HttpClient> LoginAsync(string email)
        {
            var client = CreateAnonymousClient();
            var response = await client.PostAsJsonAsync("/api/auth/login", new { email, password = Password });
            response.EnsureSuccessStatusCode();
            var tokens = await response.Content.ReadFromJsonAsync<JsonElement>();

            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", tokens.GetProperty("accessToken").GetString());
            return client;
        }
    }

    /// <summary>
    /// Todas as classes ficam na mesma coleção: dividem a API e rodam em sequência.
    /// </summary>
    [CollectionDefinition(Name)]
    public sealed class ApiCollection : ICollectionFixture<ApiFixture>
    {
        public const string Name = "Api";
    }
}
