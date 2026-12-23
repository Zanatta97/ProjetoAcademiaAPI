using System.Net;
using System.Text.Json;
using ProjetoAcademiaAPI.IntegrationTest.Infrastructure;

namespace ProjetoAcademiaAPI.IntegrationTest.Endpoints
{
    [Collection(ApiCollection.Name)]
    public sealed class ExercisesTests(ApiFixture fixture)
    {
        private const string Url = "/api/exercises";

        private static object Body(string name = "Rosca Aranha", string muscleGroup = "Biceps", string? observations = null) =>
            new { name, muscleGroup, observations };

        private static async Task<string[]> SearchAsync(HttpClient client, string query) =>
            [.. (await client.GetJsonAsync($"{Url}?pageSize=100&{query}")).Items().Select(e => e.Text("name")!)];

        [Fact]
        public async Task Create_ShouldReturnExerciseThatCanBeRead()
        {
            var client = await fixture.CreateUserClientAsync();

            var created = await client.PostJsonAsync(Url, Body(observations: "Banco inclinado"));
            var read = await client.GetJsonAsync($"{Url}/{created.Id()}");

            Assert.Equal("Rosca Aranha", read.Text("name"));
            Assert.Equal("Biceps", read.Text("muscleGroup")); // enum como texto
            Assert.Equal("Banco inclinado", read.Text("observations"));
            Assert.False(read.GetProperty("isGlobal").GetBoolean());
        }

        [Fact]
        public async Task Update_ShouldChangeExercise()
        {
            var client = await fixture.CreateUserClientAsync();
            var id = (await client.PostJsonAsync(Url, Body())).Id();

            await client.PutJsonAsync($"{Url}/{id}", Body("Rosca Inversa", "Forearms"));
            var read = await client.GetJsonAsync($"{Url}/{id}");

            Assert.Equal(("Rosca Inversa", "Forearms"), (read.Text("name"), read.Text("muscleGroup")));
        }

        [Fact]
        public async Task Archive_ShouldHideExerciseFromDefaultList_UntilUnarchived()
        {
            var client = await fixture.CreateUserClientAsync();
            var id = (await client.PostJsonAsync(Url, Body("Exercício Arquivável"))).Id();
            const string search = "search=Arquivável";

            await client.PostJsonAsync($"{Url}/{id}/archive", new { }, HttpStatusCode.OK);
            Assert.Empty(await SearchAsync(client, search));
            Assert.Single(await SearchAsync(client, $"{search}&includeArchived=true"));

            await client.PostJsonAsync($"{Url}/{id}/unarchive", new { }, HttpStatusCode.OK);
            Assert.Single(await SearchAsync(client, search));
        }

        [Fact]
        public async Task GlobalCatalog_ShouldBeVisibleToEveryUser()
        {
            var client = await fixture.CreateUserClientAsync();

            var exercise = await client.GetJsonAsync($"{Url}/{WorkoutPayloads.BenchPressId}");

            Assert.Equal(WorkoutPayloads.BenchPressName, exercise.Text("name"));
            Assert.True(exercise.GetProperty("isGlobal").GetBoolean());
        }

        [Fact]
        public async Task GlobalCatalog_ShouldNotBeEditable()
        {
            var client = await fixture.CreateUserClientAsync();
            var url = $"{Url}/{WorkoutPayloads.BenchPressId}";

            await client.PutJsonAsync(url, Body(), HttpStatusCode.BadRequest);
            await client.PostJsonAsync($"{url}/archive", new { }, HttpStatusCode.BadRequest);

            var exercise = await client.GetJsonAsync(url);
            Assert.Equal(WorkoutPayloads.BenchPressName, exercise.Text("name"));
            Assert.False(exercise.GetProperty("isArchived").GetBoolean());
        }

        [Theory]
        [InlineData("elevacao lateral")]
        [InlineData("ELEVAÇÃO LATERAL")]
        [InlineData("  Elevação Lateral  ")]
        public async Task Search_ShouldIgnoreAccentCaseAndOuterSpaces(string search)
        {
            var client = await fixture.CreateUserClientAsync();

            var names = await SearchAsync(client, $"search={Uri.EscapeDataString(search)}");

            Assert.Contains("Elevação Lateral com Halteres", names);
            Assert.All(names, name => Assert.StartsWith("Elevação Lateral", name));
        }

        [Fact]
        public async Task Search_ShouldTreatWildcardAsText()
        {
            var client = await fixture.CreateUserClientAsync();

            Assert.Empty(await SearchAsync(client, "search=%25"));
        }

        [Fact]
        public async Task List_ShouldFilterByMuscleGroup()
        {
            var client = await fixture.CreateUserClientAsync();

            var items = (await client.GetJsonAsync($"{Url}?pageSize=100&muscleGroup=Trapezius")).Items();

            Assert.NotEmpty(items);
            Assert.All(items, e => Assert.Equal("Trapezius", e.Text("muscleGroup")));
        }

        [Fact]
        public async Task OwnExercise_ShouldBeInvisibleToOtherUsers()
        {
            var owner = await fixture.CreateUserClientAsync();
            var other = await fixture.CreateUserClientAsync();
            var url = $"{Url}/{(await owner.PostJsonAsync(Url, Body("Exercício Secreto"))).Id()}";

            await (await other.GetAsync(url)).ReadJsonAsync(HttpStatusCode.NotFound);
            await other.PutJsonAsync(url, Body(), HttpStatusCode.NotFound);
            await other.PostJsonAsync($"{url}/archive", new { }, HttpStatusCode.NotFound);
            Assert.Empty(await SearchAsync(other, "search=Secreto"));
            Assert.Equal("Exercício Secreto", (await owner.GetJsonAsync(url)).Text("name"));
        }

        [Theory]
        [InlineData("page=0&pageSize=0", 1, 1)]
        [InlineData("page=-1&pageSize=-1", 1, 1)]
        [InlineData("page=1&pageSize=101", 1, 100)]
        public async Task List_ShouldClampInvalidPaging(string query, int page, int pageSize)
        {
            var client = await fixture.CreateUserClientAsync();

            var response = await client.GetJsonAsync($"{Url}?{query}");

            Assert.Equal((page, pageSize), (response.Number("page"), response.Number("pageSize")));
            Assert.Equal(pageSize, response.Items().Length);
        }

        [Fact]
        public async Task List_ShouldReturnEmptyPage_WhenPageIsHuge()
        {
            var client = await fixture.CreateUserClientAsync();

            var response = await client.GetJsonAsync($"{Url}?page={int.MaxValue}&pageSize=100");

            Assert.Empty(response.Items());
            Assert.False(response.GetProperty("hasNextPage").GetBoolean());
        }

        [Fact]
        public async Task List_ShouldNotRepeatItemsAcrossPages()
        {
            var client = await fixture.CreateUserClientAsync();
            var ids = new List<long>();
            JsonElement response;
            var page = 1;

            do
            {
                response = await client.GetJsonAsync($"{Url}?page={page++}&pageSize=50");
                ids.AddRange(response.Items().Select(e => e.Id()));
            }
            while (response.GetProperty("hasNextPage").GetBoolean());

            Assert.Equal(response.Number("totalCount"), ids.Distinct().Count());
            Assert.Equal(ids.Count, ids.Distinct().Count());
        }
    }
}
