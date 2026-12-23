using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.Workouts.Responses
{
    /// <summary>
    /// Dados de um exercício dentro de um treino, devolvidos pela API.
    /// </summary>
    /// <remarks>
    /// Record para garantir a imutabilidade dos dados e a comparação por valor.
    /// Escrito na forma posicional porque o compilador gera as propriedades como
    /// <c>public { get; init; }</c> e o construtor: o System.Text.Json só serializa propriedades
    /// públicas, e o <c>ToResponse()</c> monta o response pelo construtor.
    /// </remarks>
    /// <param name="Id">Identificador do exercício no treino.</param>
    /// <param name="ExerciseId">Identificador do exercício.</param>
    /// <param name="ExerciseName">Nome do exercício.</param>
    /// <param name="Order">Posição do exercício no treino.</param>
    /// <param name="RestSeconds">Descanso entre séries, em segundos. Nulo usa o padrão do perfil.</param>
    /// <param name="PlannedSets">Séries planejadas para o exercício.</param>
    public sealed record WorkoutExerciseResponse(
        long Id,
        long ExerciseId,
        string ExerciseName,
        int Order,
        int? RestSeconds,
        string? Observations,
        IReadOnlyList<PlannedSetResponse> PlannedSets);
}
