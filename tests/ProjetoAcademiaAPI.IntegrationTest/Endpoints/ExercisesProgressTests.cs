using ProjetoAcademiaAPI.IntegrationTest.Infrastructure;

namespace ProjetoAcademiaAPI.IntegrationTest.Endpoints
{
    [Collection(ApiCollection.Name)]
    public sealed class ExercisesProgressTests(ApiFixture fixture)
    {
        [Theory]
        [InlineData("&includeArchivedExercises=true")]
        [InlineData("&includeArchivedExercises=false")]
        [InlineData("")] // omitido vale false
        public async Task GetProgress_ShouldAcceptAnyArchivedOption(string option)
        {
            var client = await fixture.CreateUserClientAsync();

            var progress = await client.GetJsonAsync(
                $"/api/dashboard/progress?startDate=2026-01-05&endDate=2026-01-11{option}");

            Assert.Empty(progress.EnumerateArray());
        }
    }
}
