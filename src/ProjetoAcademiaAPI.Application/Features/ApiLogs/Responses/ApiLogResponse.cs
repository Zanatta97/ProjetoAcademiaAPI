using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.ApiLogs.Responses
{
    /// <summary>
    /// Dados completos de um log de requisição, devolvidos pela API.
    /// </summary>
    /// <remarks>
    /// Record para garantir a imutabilidade dos dados e a comparação por valor.
    /// Escrito na forma posicional porque o compilador gera as propriedades como
    /// <c>public { get; init; }</c> e o construtor: o System.Text.Json só serializa propriedades
    /// públicas, e o <c>ToResponse()</c> monta o response pelo construtor.
    /// </remarks>
    /// <param name="Id">Identificador do log.</param>
    /// <param name="TraceId">Identificador de rastreio da requisição.</param>
    /// <param name="OccurredAt">Data e hora da requisição, em UTC.</param>
    /// <param name="Method">Método HTTP da requisição.</param>
    /// <param name="Path">Caminho da requisição.</param>
    /// <param name="QueryString">Query string da requisição.</param>
    /// <param name="StatusCode">Código de status HTTP da resposta.</param>
    /// <param name="ElapsedMs">Tempo de processamento, em milissegundos.</param>
    /// <param name="UserId">Usuário que fez a requisição. Nulo quando anônima.</param>
    /// <param name="RequestBody">Corpo da requisição. Só gravado com o log detalhado ligado.</param>
    /// <param name="ResponseBody">Corpo da resposta. Só gravado com o log detalhado ligado.</param>
    /// <param name="ExceptionMessage">Mensagem da exceção, quando houve.</param>
    /// <param name="StackTrace">Stack trace da exceção, quando houve.</param>
    /// <param name="IsError">Se a requisição terminou em erro (exceção ou status maior ou igual a 400).</param>
    public sealed record ApiLogResponse(
        long Id,
        string TraceId,
        DateTimeOffset OccurredAt,
        string Method,
        string Path,
        string? QueryString,
        int StatusCode,
        long ElapsedMs,
        string? UserId,
        string? RequestBody,
        string? ResponseBody,
        string? ExceptionMessage,
        string? StackTrace,
        bool IsError);
}
