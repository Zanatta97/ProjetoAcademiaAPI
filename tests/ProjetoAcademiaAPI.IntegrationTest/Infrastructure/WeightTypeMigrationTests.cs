using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;
using ProjetoAcademiaAPI.Infra.Context;

namespace ProjetoAcademiaAPI.IntegrationTest.Infrastructure
{
    /// <summary>
    /// A migration muda séries que já existem em produção. Cada teste cria o próprio banco, parado na
    /// versão anterior e com dados, em vez de usar o da fixture.
    /// </summary>
    [Collection(ApiCollection.Name)]
    public sealed class WeightTypeMigrationTests : IAsyncLifetime
    {
        private const string PreviousMigration = "ExercisesSeed";
        private const string MigrationName = "AddWeightTypeAndObservations";

        private readonly TestDatabase _database = new();
        private ApiFactory? _factory;
        private AsyncServiceScope _scope;
        private AppDbContext _context = null!;

        public async Task InitializeAsync()
        {
            try
            {
                _factory = new ApiFactory(_database.ConnectionString);
                _scope = _factory.Services.CreateAsyncScope();
                _context = _scope.ServiceProvider.GetRequiredService<AppDbContext>();
                TestDatabase.EnsureIsTestDatabase(_context.Database.GetConnectionString());

                await Migrator.MigrateAsync(PreviousMigration);
                Assert.EndsWith(PreviousMigration, (await _context.Database.GetAppliedMigrationsAsync()).Last());
                Assert.EndsWith(MigrationName, (await _context.Database.GetPendingMigrationsAsync()).First());

                await ExecuteAsync(InsertOldSession);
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
            try
            {
                if (_factory is not null)
                {
                    await _scope.DisposeAsync();
                    await _factory.DisposeAsync();
                }
            }
            finally
            {
                await _database.DropAsync();
            }
        }

        private IMigrator Migrator => _context.GetService<IMigrator>();

        [Fact]
        public async Task Up_ShouldTurnOldWeightIntoKg()
        {
            await Migrator.MigrateAsync();

            Assert.Equal(MigratedSets, await ReadSetsAsync());
        }

        [Fact]
        public async Task Down_ShouldRestoreOldFormat_WhenAllSetsAreInKg()
        {
            await Migrator.MigrateAsync();

            await Migrator.MigrateAsync(PreviousMigration);

            var restored = await QueryAsync("SELECT CONCAT(weight_kg, '|', reps) FROM session_set ORDER BY [order]");
            Assert.Equal(["60.50|8", "0.00|12", "9999.99|1"], restored);
            Assert.Empty(await QueryAsync("""
                SELECT name FROM sys.columns
                WHERE object_id = OBJECT_ID('session_set') AND name IN ('weight', 'weight_type', 'observations')
                """));
            Assert.Single(await QueryAsync(
                "SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('session_set') AND name = 'weight_kg' AND is_nullable = 0"));
        }

        /// <summary>É o script, e não o MigrateAsync, que roda em produção.</summary>
        [Fact]
        public async Task IdempotentScript_ShouldMigrateOnce_WhenExecutedTwice()
        {
            var script = Migrator.GenerateScript(options: MigrationsSqlGenerationOptions.Idempotent);

            await ExecuteScriptAsync(script);
            Assert.Equal(MigratedSets, await ReadSetsAsync());
            Assert.Empty(await _context.Database.GetPendingMigrationsAsync());

            // Série em lb registrada depois do deploy: repetir o UPDATE trocaria o peso dela pelo valor em kg.
            await ExecuteAsync("UPDATE session_set SET weight = 100, weight_type = 'Lb', weight_kg = 45.36 WHERE [order] = 1");
            await ExecuteScriptAsync(script);

            var sets = await ReadSetsAsync();
            Assert.Equal(["100.00|Lb|45.36|NULL|8", .. MigratedSets.Skip(1)], sets);
        }

        private static readonly string[] MigratedSets =
            ["60.50|Kg|60.50|NULL|8", "0.00|Kg|0.00|NULL|12", "9999.99|Kg|9999.99|NULL|1"];

        private Task<string[]> ReadSetsAsync() => QueryAsync("""
            SELECT CONCAT(weight, '|', weight_type, '|', ISNULL(CAST(weight_kg AS varchar(20)), 'NULL'), '|',
                          ISNULL(observations, 'NULL'), '|', reps)
            FROM session_set ORDER BY [order]
            """);

        private const string InsertOldSession = """
            DECLARE @user uniqueidentifier = NEWID(), @workout bigint, @session bigint;

            INSERT INTO asp_net_users (id, email_confirmed, phone_number_confirmed, two_factor_enabled, lockout_enabled, access_failed_count)
            VALUES (@user, 0, 0, 0, 0, 0);

            INSERT INTO workouts (user_id, name, days_of_week, is_archived) VALUES (@user, N'Treino', N'Monday', 0);
            SET @workout = SCOPE_IDENTITY();

            INSERT INTO workout_sessions (user_id, client_id, workout_id, started_at, finished_at, duration_seconds, total_volume_kg)
            VALUES (@user, NEWID(), @workout, '2026-01-05T10:00:00-03:00', '2026-01-05T11:00:00-03:00', 3600, 484);
            SET @session = SCOPE_IDENTITY();

            INSERT INTO session_set (user_id, workout_session_id, exercise_id, [order], set_type, weight_kg, reps, completed_at, is_personal_record)
            VALUES (@user, @session, 1, 1, N'Working', 60.5, 8, '2026-01-05T10:10:00-03:00', 1),
                   (@user, @session, 1, 2, N'Working', 0, 12, '2026-01-05T10:20:00-03:00', 0),
                   (@user, @session, 1, 3, N'Working', 9999.99, 1, '2026-01-05T10:30:00-03:00', 0);
            """;

        private async Task<SqlConnection> OpenAsync()
        {
            TestDatabase.EnsureIsTestDatabase(_database.ConnectionString);
            var connection = new SqlConnection(_database.ConnectionString);
            await connection.OpenAsync();
            return connection;
        }

        private static async Task ExecuteAsync(SqlConnection connection, string sql)
        {
            await using var command = connection.CreateCommand();
            command.CommandText = sql;
            await command.ExecuteNonQueryAsync();
        }

        private async Task ExecuteAsync(string sql)
        {
            await using var connection = await OpenAsync();
            await ExecuteAsync(connection, sql);
        }

        /// <summary>
        /// GO é um separador do cliente, não SQL. Os lotes usam a mesma conexão porque a transação do
        /// script começa em um e termina em outro.
        /// </summary>
        private async Task ExecuteScriptAsync(string script)
        {
            await using var connection = await OpenAsync();
            // Exigidas pelos índices filtrados do Identity; deixadas explícitas por dependerem do cliente.
            await ExecuteAsync(connection, "SET QUOTED_IDENTIFIER, ANSI_NULLS, ANSI_PADDING, ANSI_WARNINGS, ARITHABORT, CONCAT_NULL_YIELDS_NULL ON; SET NUMERIC_ROUNDABORT OFF;");

            foreach (var batch in Regex.Split(script, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase))
            {
                if (!string.IsNullOrWhiteSpace(batch))
                    await ExecuteAsync(connection, batch);
            }
        }

        private async Task<string[]> QueryAsync(string sql)
        {
            await using var connection = await OpenAsync();
            await using var command = connection.CreateCommand();
            command.CommandText = sql;
            await using var reader = await command.ExecuteReaderAsync();

            var rows = new List<string>();
            while (await reader.ReadAsync())
                rows.Add(reader.GetValue(0).ToString()!);
            return [.. rows];
        }
    }
}
