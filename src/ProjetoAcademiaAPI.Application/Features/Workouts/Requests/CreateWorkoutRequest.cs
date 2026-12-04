using ProjetoAcademiaAPI.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.Workouts.Requests
{
    /// <summary>
    /// Representa uma solicitação para criar um treino.
    /// </summary>
    /// <remarks>
    /// Record para garantir a imutabilidade dos dados e a comparação por valor.
    /// Escrito na forma posicional porque o compilador gera as propriedades como
    /// <c>public { get; init; }</c> e o construtor: o System.Text.Json precisa de propriedades
    /// públicas para preencher o request a partir do corpo da requisição.
    /// </remarks>
    /// <param name="Name">Nome do treino.</param>
    /// <param name="Observations">Observações sobre o treino.</param>
    /// <param name="DaysOfWeek">Dias da semana em que o treino é feito.</param>
    /// <param name="Exercises">Exercícios do treino, na ordem de execução.</param>
    public sealed record CreateWorkoutRequest(
        string Name,
        string? Observations,
        DaysOfWeek DaysOfWeek,
        IReadOnlyList<WorkoutExerciseRequest> Exercises);
}
