using Microsoft.Extensions.Options;
using ProjetoAcademiaAPI.Application.Interfaces;
using ProjetoAcademiaAPI.Domain.Entities;
using System.Diagnostics;
using System.Security.Claims;
using System.Text;

namespace ProjetoAcademiaAPI.Api.Logging
{
    internal sealed class RequestLoggindMiddleware(
        RequestDelegate next,
        IApiLogSwitch logSwitch,
        ApiLogQueue queue,
        IOptions<ApiLoggingOptions> options
        )
    {
        private readonly ApiLoggingOptions _options = options.Value;

        public async Task InvokeAsync(HttpContext context)
        {
            if (Matches(context.Request.Path, _options.IgnoredPaths))
            {
                await next(context);
                return;
            }

            var detailed = logSwitch.IsEnabled;

            // /api/auth/* nunca grava corpo nem query string: login leva a senha no corpo, e os links
            // de confirmação levam token na URL. O header Authorization não é gravado em lugar nenhum.
            var captureDetails = detailed && !Matches(context.Request.Path, _options.BodyExcludedPaths);

            var requestBody = captureDetails ? await ReadRequestBodyAsync(context.Request) : null;

            // O stream de resposta só escreve. Para ler o que saiu, troca por um MemoryStream e copia
            // de volta no fim. Só acontece com o detalhado ligado.
            var originalResponseBody = context.Response.Body;
            using var responseBuffer = captureDetails ? new MemoryStream() : null;
            if (responseBuffer is not null)
                context.Response.Body = responseBuffer;

            var stopwatch = Stopwatch.StartNew();

            try
            {
                await next(context);
            }
            finally
            {
                stopwatch.Stop();

                var responseBody = responseBuffer is null
                    ? null
                    : await CopyResponseBackAsync(context, responseBuffer, originalResponseBody);

                var exception = context.GetLoggedException();

                if (detailed || exception is not null || context.Response.StatusCode >= 400)
                {
                    queue.Enqueue(ApiLog.Create(
                        traceId: context.GetTraceId(),
                        ocurredAt: DateTimeOffset.UtcNow,
                        method: context.Request.Method,
                        path: context.Request.Path,
                        queryString: captureDetails ? context.Request.QueryString.Value : null,
                        statusCode: context.Response.StatusCode,
                        elapsedMs: stopwatch.ElapsedMilliseconds,
                        userId: GetUserId(context),
                        requestBody: Truncate(requestBody),
                        responseBody: Truncate(responseBody),
                        exception: exception));
                }
            }
        }

        // StartsWithSegments: "/api/auth" casa com "/api/auth/login", mas não com "/api/authors".
        private static bool Matches(PathString path, string[] prefixes) =>
            prefixes.Any(prefix => path.StartsWithSegments(prefix, StringComparison.OrdinalIgnoreCase));

        private static async Task<string> ReadRequestBodyAsync(HttpRequest request)
        {
            // Sem EnableBuffering o corpo só pode ser lido uma vez, e o controller receberia vazio.
            request.EnableBuffering();

            using var reader = new StreamReader(request.Body, Encoding.UTF8, leaveOpen: true);
            var body = await reader.ReadToEndAsync(request.HttpContext.RequestAborted);
            request.Body.Position = 0;

            return body;
        }

        private static async Task<string> CopyResponseBackAsync(HttpContext context, MemoryStream buffer, Stream original)
        {
            buffer.Position = 0;
            using var reader = new StreamReader(buffer, Encoding.UTF8, leaveOpen: true);
            var body = await reader.ReadToEndAsync();

            buffer.Position = 0;
            await buffer.CopyToAsync(original);
            context.Response.Body = original;

            return body;
        }

        private static string? GetUserId(HttpContext context) =>
            context.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? null;
        
        private string? Truncate(string? value) =>
            value is null || value.Length <= _options.MaxBodyLength ? value : value[.._options.MaxBodyLength];
    }
}
