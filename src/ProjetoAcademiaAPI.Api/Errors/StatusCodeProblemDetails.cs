using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace ProjetoAcademiaAPI.Api.Errors
{
    /// <summary>
    /// Escreve o corpo das respostas de erro que saem só com o status, como o 401 e o 403 da autorização.
    /// </summary>
    internal static class StatusCodeProblemDetails
    {
        public static async Task WriteAsync(StatusCodeContext context)
        {
            var http = context.HttpContext;
            var status = http.Response.StatusCode;

            var problemDetails = http.RequestServices.GetRequiredService<IProblemDetailsService>();
            await problemDetails.TryWriteAsync(new ProblemDetailsContext
            {
                HttpContext = http,
                ProblemDetails = new ProblemDetails { Status = status, Title = GetTitle(status) }
            });
        }

        private static string GetTitle(int status) => status switch
        {
            StatusCodes.Status401Unauthorized => "Não autorizado",
            StatusCodes.Status403Forbidden => "Acesso negado",
            StatusCodes.Status404NotFound => "Não encontrado",
            StatusCodes.Status405MethodNotAllowed => "Método não permitido",
            StatusCodes.Status415UnsupportedMediaType => "Tipo de conteúdo não suportado",
            >= StatusCodes.Status500InternalServerError => "Erro inesperado",
            _ => "Requisição inválida"
        };
    }
}
