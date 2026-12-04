using ProjetoAcademiaAPI.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.Exercises.Responses
{
    public sealed record ExerciseResponse(long Id,
        string Name,
        MuscleGroup MuscleGroup,
        bool IsArchived,
        string? Observations, 
        bool IsGlobal);
}
