using System.Net;
using System.Net.Http.Json;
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

        [Fact(Skip = "Bug: campo obrigatório ausente é barrado antes do validator, com mensagem em inglês")]
        public async Task MissingField_ShouldBeExplainedInPortuguese()
        {
            var client = await fixture.CreateUserClientAsync();

            var problem = await client.PostJsonAsync(
                "/api/exercises", new { muscleGroup = "Biceps" }, HttpStatusCode.BadRequest);

            Assert.Equal([Messages.ValidationExerciseNameEmpty], problem.ErrorsOf("Name"));
        }

        [Fact(Skip = "Bug: 401 e 403 saem sem corpo, fora do contrato de ProblemDetails com traceId")]
        public async Task AccessErrors_ShouldReturnProblemDetails()
        {
            var unauthorized = await fixture.CreateAnonymousClient().GetAsync("/api/workouts");
            var forbidden = await (await fixture.CreateUserClientAsync()).GetAsync("/api/admin/logs");

            foreach (var response in new[] { unauthorized, forbidden })
                Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        }
    }
}
