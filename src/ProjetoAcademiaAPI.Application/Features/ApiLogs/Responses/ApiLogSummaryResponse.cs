using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.ApiLogs.Responses
{
    /// <summary>
    /// Dados resumidos de um log de requisição, devolvidos na listagem da API.
    /// </summary>
    /// <remarks>
    /// Record para garantir a imutabilidade dos dados e a comparação por valor.
    /// Escrito na forma posicional porque o compilador gera as propriedades como
    /// <c>public { get; init; }</c> e o construtor: o System.Text.Json só serializa propriedades
    /// públicas, e o <c>ToSummaryResponse()</c> monta o response pelo construtor.
    /// Não traz corpo, exceção nem stack trace, para a página da lista ficar leve; o detalhe
    /// completo fica no <see cref="ApiLogResponse"/>.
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
    /// <param name="IsError">Se a requisição terminou em erro (exceção ou status maior ou igual a 400).</param>
    public sealed record ApiLogSummaryResponse(
        long Id,
        string TraceId,
        DateTimeOffset OccurredAt,
        string Method,
        string Path,
        string? QueryString,
        int StatusCode,
        long ElapsedMs,
        string? UserId,
        bool IsError);
}
