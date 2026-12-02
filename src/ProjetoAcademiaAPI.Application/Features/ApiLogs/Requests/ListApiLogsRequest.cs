using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.ApiLogs.Requests
{
    /// <summary>
    /// Representa os filtros da listagem de logs de requisição.
    /// </summary>
    /// <remarks>
    /// Record para garantir a imutabilidade dos dados e a comparação por valor.
    /// Escrito na forma posicional porque o compilador gera as propriedades como
    /// <c>public { get; init; }</c> e o construtor: o model binding precisa de propriedades
    /// públicas para preencher o request a partir da query string.
    /// </remarks>
    /// <param name="From">Início do período, inclusivo. Nulo não filtra.</param>
    /// <param name="To">Fim do período, exclusivo. Nulo não filtra.</param>
    /// <param name="UserId">Usuário que fez a requisição. Nulo ou vazio não filtra.</param>
    /// <param name="Path">Início do caminho da requisição (filtro por prefixo). Nulo ou vazio não filtra.</param>
    /// <param name="StatusCode">Código de status HTTP exato. Nulo não filtra.</param>
    /// <param name="OnlyErrors">Se verdadeiro, a listagem traz só as requisições com erro.</param>
    public sealed record ListApiLogsRequest(
        DateTimeOffset? From,
        DateTimeOffset? To,
        string? UserId,
        string? Path,
        int? StatusCode,
        bool OnlyErrors = false);
}
