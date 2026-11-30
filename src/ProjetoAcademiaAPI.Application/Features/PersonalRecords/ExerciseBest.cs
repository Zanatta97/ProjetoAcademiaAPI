using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.PersonalRecords
{
    /// <summary>
    /// Melhor série registrada de um exercício, usada no cálculo de recorde pessoal.
    /// </summary>
    /// <remarks>
    /// Record para garantir a imutabilidade dos dados e a comparação por valor.
    /// Escrito na forma posicional, no mesmo padrão dos requests e responses: o compilador gera
    /// as propriedades como <c>public { get; init; }</c> e o construtor.
    /// </remarks>
    /// <param name="ExerciseId">Identificador do exercício.</param>
    /// <param name="WeightKg">Carga da melhor série, em kg.</param>
    /// <param name="Reps">Repetições da melhor série.</param>
    public sealed record ExerciseBest(
        long ExerciseId,
        decimal WeightKg,
        int Reps);
}
