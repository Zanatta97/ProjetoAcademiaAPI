using Microsoft.Data.SqlClient;

namespace ProjetoAcademiaAPI.IntegrationTest.Infrastructure
{
    /// <summary>
    /// Banco descartável no LocalDB. A connection string nasce aqui: nunca é lida da API nem de
    /// variável de ambiente, para a suíte não ter como alcançar um banco de verdade.
    /// </summary>
    public sealed class TestDatabase
    {
        private const string Server = @"(localdb)\MSSQLLocalDB";
        private const string NamePrefix = "ProjetoAcademiaTests_";

        public string Name { get; } = $"{NamePrefix}{Guid.NewGuid():N}";

        public string ConnectionString => BuildConnectionString(Name);

        /// <summary>
        /// Trava de segurança: chamada antes de migrar e antes de apagar.
        /// </summary>
        public static void EnsureIsTestDatabase(string? connectionString)
        {
            var target = new SqlConnectionStringBuilder(connectionString);

            if (!string.Equals(target.DataSource, Server, StringComparison.OrdinalIgnoreCase)
                || !target.InitialCatalog.StartsWith(NamePrefix, StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    $"Os testes só podem usar um banco {NamePrefix}* em {Server}. " +
                    $"Recebido: '{target.InitialCatalog}' em '{target.DataSource}'.");
            }
        }

        public async Task DropAsync()
        {
            EnsureIsTestDatabase(ConnectionString);
            SqlConnection.ClearAllPools();

            await using var connection = new SqlConnection(BuildConnectionString("master"));
            await connection.OpenAsync();
            await using var command = connection.CreateCommand();
            // O nome vem da própria classe (prefixo fixo + Guid): não há entrada externa no SQL.
            command.CommandText = $"""
                IF DB_ID('{Name}') IS NOT NULL
                BEGIN
                    ALTER DATABASE [{Name}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
                    DROP DATABASE [{Name}];
                END
                """;
            await command.ExecuteNonQueryAsync();
        }

        private static string BuildConnectionString(string database) =>
            new SqlConnectionStringBuilder
            {
                DataSource = Server,
                InitialCatalog = database,
                IntegratedSecurity = true,
                // O LocalDB pode estar parado e demora a subir na primeira conexão.
                ConnectTimeout = 60
            }.ConnectionString;
    }
}
