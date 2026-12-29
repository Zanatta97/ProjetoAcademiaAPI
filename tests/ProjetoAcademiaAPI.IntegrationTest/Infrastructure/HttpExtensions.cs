using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace ProjetoAcademiaAPI.IntegrationTest.Infrastructure
{
    /// <summary>
    /// Os testes leem o JSON cru: assim conferem o contrato que o app recebe, e um campo novo na
    /// resposta não quebra a suíte.
    /// </summary>
    internal static class HttpExtensions
    {
        /// <summary>Confere o status e devolve o corpo. Na falha, mostra o corpo recebido.</summary>
        public static async Task<JsonElement> ReadJsonAsync(
            this HttpResponseMessage response, HttpStatusCode expected = HttpStatusCode.OK)
        {
            var body = await response.Content.ReadAsStringAsync();
            Assert.True(expected == response.StatusCode, $"Esperado {expected}, recebido {response.StatusCode}: {body}");
            return JsonSerializer.Deserialize<JsonElement>(body);
        }

        public static async Task<JsonElement> GetJsonAsync(this HttpClient client, string url) =>
            await (await client.GetAsync(url)).ReadJsonAsync();

        public static async Task<JsonElement> PostJsonAsync(
            this HttpClient client, string url, object body, HttpStatusCode expected = HttpStatusCode.Created) =>
            await (await client.PostAsJsonAsync(url, body)).ReadJsonAsync(expected);

        public static async Task<JsonElement> PutJsonAsync(
            this HttpClient client, string url, object body, HttpStatusCode expected = HttpStatusCode.OK) =>
            await (await client.PutAsJsonAsync(url, body)).ReadJsonAsync(expected);

        public static long Id(this JsonElement json) => json.GetProperty("id").GetInt64();

        public static string? Text(this JsonElement json, string property) => json.GetProperty(property).GetString();

        public static int Number(this JsonElement json, string property) => json.GetProperty(property).GetInt32();

        public static decimal Decimal(this JsonElement json, string property) => json.GetProperty(property).GetDecimal();

        public static bool IsNull(this JsonElement json, string property) =>
            json.GetProperty(property).ValueKind == JsonValueKind.Null;

        public static JsonElement[] Array(this JsonElement json, string property) =>
            [.. json.GetProperty(property).EnumerateArray()];

        public static JsonElement[] Items(this JsonElement page) => [.. page.GetProperty("items").EnumerateArray()];

        /// <summary>Mensagens de um campo em um ValidationProblemDetails; vazio se o campo não falhou.</summary>
        public static string[] ErrorsOf(this JsonElement problem, string field) =>
            problem.GetProperty("errors").TryGetProperty(field, out var messages)
                ? [.. messages.EnumerateArray().Select(m => m.GetString()!)]
                : [];
    }
}
