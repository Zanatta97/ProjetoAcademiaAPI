using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.ApiLogs.Requests
{
    /// <summary>
    /// Representa a alteração das configurações do log de requisições.
    /// </summary>
    /// <remarks>
    /// Record para garantir a imutabilidade dos dados e a comparação por valor.
    /// Escrito na forma posicional porque o compilador gera as propriedades como
    /// <c>public { get; init; }</c> e o construtor: o System.Text.Json precisa de propriedades
    /// públicas para preencher o request a partir do corpo.
    /// </remarks>
    /// <param name="DetailedLoggingEnabled">Se verdadeiro, liga o log detalhado (todas as requisições, com corpo).</param>
    public sealed record UpdateApiLogSettingsRequest(
        bool DetailedLoggingEnabled);
}
