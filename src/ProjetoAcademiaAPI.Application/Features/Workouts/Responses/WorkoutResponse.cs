using ProjetoAcademiaAPI.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.Workouts.Responses
{
    /// <summary>
    /// Dados de um treino devolvidos pela API.
    /// </summary>
    /// <remarks>
    /// Record para garantir a imutabilidade dos dados e a comparação por valor.
    /// Escrito na forma posicional porque o compilador gera as propriedades como
    /// <c>public { get; init; }</c> e o construtor: o System.Text.Json só serializa propriedades
    /// públicas, e o <c>ToResponse()</c> monta o response pelo construtor.
    /// </remarks>
    /// <param name="Id">Identificador do treino.</param>
    /// <param name="Name">Nome do treino.</param>
    /// <param name="Observations">Observações sobre o treino.</param>
    /// <param name="DaysOfWeek">Dias da semana em que o treino é feito.</param>
    /// <param name="Exercises">Exercícios do treino, na ordem de execução.</param>
    public sealed record WorkoutResponse(
        long Id,
        string Name,
        string? Observations,
        DaysOfWeek DaysOfWeek,
        IReadOnlyList<WorkoutExerciseResponse> Exercises);
}
