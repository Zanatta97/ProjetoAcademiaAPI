using System.Net;
using System.Text;
using System.Text.Json;
using ProjetoAcademiaAPI.Domain.Common;
using ProjetoAcademiaAPI.IntegrationTest.Infrastructure;

namespace ProjetoAcademiaAPI.IntegrationTest.Endpoints
{
    [Collection(ApiCollection.Name)]
    public sealed class ErrorFormatTests(ApiFixture fixture)
    {
        [Fact]
        public async Task NotFound_ShouldReturnProblemDetailsWithTraceId()
        {
            var client = await fixture.CreateUserClientAsync();

            var response = await client.GetAsync($"/api/workouts/{long.MaxValue}");
            var problem = await response.ReadJsonAsync(HttpStatusCode.NotFound);

            Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
            Assert.Equal(404, problem.Number("status"));
            Assert.Equal("Não encontrado", problem.Text("title"));
            Assert.False(string.IsNullOrEmpty(problem.Text("traceId")));
        }

        [Fact]
        public async Task Validation_ShouldListEveryInvalidFieldInPortuguese()
        {
            var client = await fixture.CreateUserClientAsync();

            var problem = await client.PostJsonAsync("/api/exercises",
                new { name = "", muscleGroup = 99, observations = new string('a', 501) }, HttpStatusCode.BadRequest);

            Assert.Equal("Dados inválidos", problem.Text("title"));
            Assert.False(string.IsNullOrEmpty(problem.Text("traceId")));
            Assert.Equal([Messages.ValidationExerciseNameEmpty], problem.ErrorsOf("Name"));
            Assert.Equal([Messages.ValidationExerciseMuscleGroupInvalid], problem.ErrorsOf("MuscleGroup"));
            Assert.Equal(["As observações devem ter no máximo 500 caracteres."], problem.ErrorsOf("Observations"));
        }

        [Fact]
        public async Task Validation_ShouldPointToTheInvalidChild()
        {
            var client = await fixture.CreateUserClientAsync();
            var body = WorkoutPayloads.Workout("Treino",
                WorkoutPayloads.Exercise(1),
                WorkoutPayloads.Exercise(2, 90, WorkoutPayloads.PlannedSet(quantity: 0)));

            var problem = await client.PostJsonAsync("/api/workouts", body, HttpStatusCode.BadRequest);

            Assert.Equal([Messages.ValidationPlannedSetsQuantityZero],
                problem.ErrorsOf("Exercises[1].PlannedSets[0].Quantity"));
        }

        [Fact]
        public async Task UnknownEnumText_ShouldReturn400()
        {
            var client = await fixture.CreateUserClientAsync();

            await client.PostJsonAsync("/api/exercises",
                new { name = "Rosca", muscleGroup = "Inexistente" }, HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task MissingField_ShouldBeExplainedInPortuguese()
        {
            var client = await fixture.CreateUserClientAsync();

            var problem = await client.PostJsonAsync(
                "/api/exercises", new { muscleGroup = "Biceps" }, HttpStatusCode.BadRequest);

            Assert.Equal([Messages.ValidationExerciseNameEmpty], problem.ErrorsOf("Name"));
        }

        [Fact]
        public async Task AccessErrors_ShouldReturnProblemDetails()
        {
            var anonymous = fixture.CreateAnonymousClient();
            var user = await fixture.CreateUserClientAsync();

            var unauthorized = await anonymous.GetAsync("/api/workouts");
            await AssertProblemAsync(unauthorized, HttpStatusCode.Unauthorized, "Não autorizado");
            Assert.Equal("Bearer", Assert.Single(unauthorized.Headers.WwwAuthenticate).Scheme);

            await AssertProblemAsync(await user.GetAsync("/api/admin/logs"), HttpStatusCode.Forbidden, "Acesso negado");
            await AssertProblemAsync(await user.GetAsync("/api/inexistente"), HttpStatusCode.NotFound, "Não encontrado");
            await AssertProblemAsync(await user.DeleteAsync("/api/exercises"), HttpStatusCode.MethodNotAllowed, "Método não permitido");
        }

        [Theory]
        [InlineData("{ \"name\": ")]
        [InlineData("{ \"name\": \"Rosca\", \"muscleGroup\": \"Inexistente\" }")]
        [InlineData("{ \"name\": 5, \"muscleGroup\": \"Biceps\" }")]
        public async Task InvalidJson_ShouldBeExplainedInPortuguese_WithoutInternalDetails(string json)
        {
            var client = await fixture.CreateUserClientAsync();

            var response = await client.PostAsync("/api/exercises", new StringContent(json, Encoding.UTF8, "application/json"));
            var problem = await AssertProblemAsync(response, HttpStatusCode.BadRequest, "Dados inválidos");

            var field = Assert.Single(problem.GetProperty("errors").EnumerateObject());
            Assert.Equal([Messages.RequestValueInvalid], problem.ErrorsOf(field.Name));
        }

        // O /api/auth não passa pelo MVC: a leitura do corpo é outra.
        [Theory]
        [InlineData("{")]
        [InlineData("{}")]
        public async Task InvalidAuthJson_ShouldBeExplainedInPortuguese_WithoutInternalDetails(string json)
        {
            var response = await fixture.CreateAnonymousClient()
                .PostAsync("/api/auth/register", new StringContent(json, Encoding.UTF8, "application/json"));
            var problem = await AssertProblemAsync(response, HttpStatusCode.BadRequest, "Dados inválidos");

            Assert.Equal([Messages.RequestValueInvalid], problem.ErrorsOf("$"));
        }

        [Theory]
        [InlineData("")]
        [InlineData("null")]
        public async Task EmptyBody_ShouldBeExplainedInPortuguese(string json)
        {
            var client = await fixture.CreateUserClientAsync();

            var response = await client.PostAsync("/api/exercises", new StringContent(json, Encoding.UTF8, "application/json"));
            var problem = await AssertProblemAsync(response, HttpStatusCode.BadRequest, "Dados inválidos");

            Assert.Equal([Messages.RequestBodyEmpty], problem.ErrorsOf(""));
        }

        [Fact]
        public async Task InvalidQueryValue_ShouldBeExplainedInPortuguese()
        {
            var client = await fixture.CreateUserClientAsync();

            var response = await client.GetAsync("/api/exercises?includeArchived=talvez");
            var problem = await AssertProblemAsync(response, HttpStatusCode.BadRequest, "Dados inválidos");

            Assert.Equal([Messages.RequestValueNotAccepted("talvez")], problem.ErrorsOf("IncludeArchived"));
        }

        private static async Task<JsonElement> AssertProblemAsync(
            HttpResponseMessage response, HttpStatusCode status, string title)
        {
            var problem = await response.ReadJsonAsync(status);

            Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
            Assert.Equal((int)status, problem.Number("status"));
            Assert.Equal(title, problem.Text("title"));
            Assert.False(string.IsNullOrEmpty(problem.Text("traceId")));
            return problem;
        }
    }
}
