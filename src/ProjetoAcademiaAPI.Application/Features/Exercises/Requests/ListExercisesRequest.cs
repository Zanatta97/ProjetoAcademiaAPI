using ProjetoAcademiaAPI.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.Exercises.Requests
{
    /// <summary>
    /// Representa os filtros da listagem de exercícios.
    /// </summary>
    /// <remarks>
    /// Record para garantir a imutabilidade dos dados e a comparação por valor.
    /// Escrito na forma posicional porque o compilador gera as propriedades como
    /// <c>public { get; init; }</c> e o construtor: o model binding precisa de propriedades
    /// públicas para preencher o request a partir da query string.
    /// </remarks>
    /// <param name="Search">Trecho do nome a buscar. Nulo ou vazio não filtra.</param>
    /// <param name="MuscleGroup">Grupo muscular a filtrar. Nulo não filtra.</param>
    /// <param name="IncludeArchived">Se verdadeiro, a listagem traz também os exercícios arquivados.</param>
    public sealed record ListExercisesRequest(
        string? Search,
        MuscleGroup? MuscleGroup,
        bool IncludeArchived = false);
}
