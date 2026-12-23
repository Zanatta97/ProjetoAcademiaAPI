using ProjetoAcademiaAPI.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.Workouts.Requests
{
    /// <summary>
    /// Representa uma solicitação para adicionar um exercício a um treino.
    /// </summary>
    /// <remarks>
    /// Record para garantir a imutabilidade dos dados e a comparação por valor.
    /// Escrito na forma posicional porque o compilador gera as propriedades como
    /// <c>public { get; init; }</c> e o construtor: o System.Text.Json precisa de propriedades
    /// públicas para preencher o request a partir do corpo da requisição.
    /// </remarks>
    /// <param name="ExerciseId">Identificador do exercício.</param>
    /// <param name="RestSeconds">Descanso entre séries, em segundos. Nulo usa o padrão do perfil.</param>
    /// <param name="PlannedSets">Séries planejadas para o exercício.</param>
    public sealed record WorkoutExerciseRequest(
        long ExerciseId,
        int? RestSeconds,
        string? Observations,
        IReadOnlyList<PlannedSetRequest> PlannedSets);
}
