using ProjetoAcademiaAPI.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.Workouts.Requests
{
    /// <summary>
    /// Representa uma série planejada dentro de um exercício do treino.
    /// </summary>
    /// <remarks>
    /// Record para garantir a imutabilidade dos dados e a comparação por valor.
    /// Escrito na forma posicional porque o compilador gera as propriedades como
    /// <c>public { get; init; }</c> e o construtor: o System.Text.Json precisa de propriedades
    /// públicas para preencher o request a partir do corpo da requisição.
    /// </remarks>
    /// <param name="Quantity">Quantidade de séries deste tipo.</param>
    /// <param name="SetType">Tipo da série.</param>
    /// <param name="TargetRepsMin">Repetições alvo (mínimo da faixa).</param>
    /// <param name="TargetRepsMax">Máximo da faixa de repetições. Nulo quando o alvo é fixo.</param>
    /// <param name="DropTargetReps">Repetições alvo de cada drop. Só para drop-set.</param>
    public sealed record PlannedSetRequest(
        int Quantity,
        SetType SetType,
        int TargetRepsMin,
        int? TargetRepsMax,
        int[]? DropTargetReps);
}
