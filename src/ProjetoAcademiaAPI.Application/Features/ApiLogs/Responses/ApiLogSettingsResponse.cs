using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.ApiLogs.Responses
{
    /// <summary>
    /// Configurações atuais do log de requisições, devolvidas pela API.
    /// </summary>
    /// <remarks>
    /// Record para garantir a imutabilidade dos dados e a comparação por valor.
    /// Escrito na forma posicional porque o compilador gera as propriedades como
    /// <c>public { get; init; }</c> e o construtor: o System.Text.Json só serializa propriedades
    /// públicas.
    /// </remarks>
    /// <param name="DetailedLoggingEnabled">Se o log detalhado está ligado. Desligado, só os erros são gravados, sem corpo.</param>
    public sealed record ApiLogSettingsResponse(
        bool DetailedLoggingEnabled);
}
