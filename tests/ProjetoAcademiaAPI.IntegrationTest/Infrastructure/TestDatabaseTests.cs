namespace ProjetoAcademiaAPI.IntegrationTest.Infrastructure
{
    /// <summary>A trava é o que separa a suíte do banco de verdade, então ela também é testada.</summary>
    public sealed class TestDatabaseTests
    {
        [Theory]
        [InlineData(@"Server=(localdb)\mssqllocaldb;Database=ProjetoAcademia;Trusted_Connection=True;")]
        [InlineData("Server=servidor.database.windows.net;Database=ProjetoAcademiaTests_1;")]
        [InlineData(@"Server=(localdb)\MSSQLLocalDB;")]
        [InlineData(null)]
        public void EnsureIsTestDatabase_ShouldThrow_WhenTargetIsNotDisposable(string? connectionString)
        {
            Assert.Throws<InvalidOperationException>(() => TestDatabase.EnsureIsTestDatabase(connectionString));
        }

        [Fact]
        public void EnsureIsTestDatabase_ShouldAcceptOwnConnectionString()
        {
            TestDatabase.EnsureIsTestDatabase(new TestDatabase().ConnectionString);
        }
    }
}
