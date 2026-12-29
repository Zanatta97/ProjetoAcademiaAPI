using ProjetoAcademiaAPI.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.Workouts.Responses
{
    /// <param name="SetNumber">Posição dentro do tipo: 1ª de trabalho, 2ª de trabalho...</param>
    public sealed record LastSetResponse(
        SetType SetType,
        int SetNumber,
        decimal Weight,
        WeightType WeightType,
        int Reps,
        string? Observations);
}
