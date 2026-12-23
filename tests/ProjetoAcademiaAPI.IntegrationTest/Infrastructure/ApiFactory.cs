using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace ProjetoAcademiaAPI.IntegrationTest.Infrastructure
{
    /// <summary>Sobe a API de verdade, em memória, apontando para o banco de teste.</summary>
    public sealed class ApiFactory : WebApplicationFactory<Program>
    {
        private readonly string _connectionString;
        private readonly IReadOnlyDictionary<string, string> _settings;

        public ApiFactory(string connectionString, IReadOnlyDictionary<string, string>? settings = null)
        {
            _connectionString = connectionString;
            // O limite padrão é 10 por minuto por IP, e todos os testes saem do mesmo endereço.
            _settings = settings ?? AuthLimit(10_000);

            // Fora de Development há redirecionamento para HTTPS: o cliente já começa nele.
            ClientOptions.BaseAddress = new Uri("https://localhost");
        }

        /// <summary>Limite de tentativas em /api/auth, na seção que a API lê hoje.</summary>
        public static Dictionary<string, string> AuthLimit(int permitLimit, string section = "RateLimit:Auth") =>
            new() { [$"{section}:PermitLimit"] = permitLimit.ToString() };

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            // Ambiente próprio: só o appsettings.json é lido. Ele não tem connection string nem
            // grava em Logs/, ao contrário do appsettings.Development.json.
            builder.UseEnvironment("Testing");

            // UseSetting, e não ConfigureAppConfiguration: o AddInfra lê a connection string durante o
            // registro dos serviços, antes de o ConfigureAppConfiguration da fábrica ser aplicado.
            builder.UseSetting("ConnectionStrings:DefaultConnection", _connectionString);

            // Conflitos e erros são provocados de propósito: sem isto o console enche de stack trace.
            foreach (var level in new[] { "Default", "Override:Microsoft.AspNetCore", "Override:Microsoft.EntityFrameworkCore" })
                builder.UseSetting($"Serilog:MinimumLevel:{level}", "Fatal");

            foreach (var (key, value) in _settings)
                builder.UseSetting(key, value);
        }
    }
}
