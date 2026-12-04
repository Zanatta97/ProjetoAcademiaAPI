using ProjetoAcademiaAPI.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.Workouts.Responses
{
    /// <summary>
    /// Dados de uma série planejada, devolvidos pela API.
    /// </summary>
    /// <remarks>
    /// Record para garantir a imutabilidade dos dados e a comparação por valor.
    /// Escrito na forma posicional porque o compilador gera as propriedades como
    /// <c>public { get; init; }</c> e o construtor: o System.Text.Json só serializa propriedades
    /// públicas, e o <c>ToResponse()</c> monta o response pelo construtor.
    /// </remarks>
    /// <param name="Id">Identificador da série planejada.</param>
    /// <param name="Order">Posição da série no exercício.</param>
    /// <param name="Quantity">Quantidade de séries deste tipo.</param>
    /// <param name="SetType">Tipo da série.</param>
    /// <param name="TargetRepsMin">Repetições alvo (mínimo da faixa).</param>
    /// <param name="TargetRepsMax">Máximo da faixa de repetições. Nulo quando o alvo é fixo.</param>
    /// <param name="DropTargetReps">Repetições alvo de cada drop. Só para drop-set.</param>
    public sealed record PlannedSetResponse(
        long Id,
        int Order,
        int Quantity,
        SetType SetType,
        int? TargetRepsMin,
        int? TargetRepsMax,
        int[]? DropTargetReps);
}
