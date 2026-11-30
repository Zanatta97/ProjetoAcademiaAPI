using ProjetoAcademiaAPI.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.Exercises.Requests
{
    public sealed record CreateExerciseRequest(string Name,
        MuscleGroup MuscleGroup,
        string? Observations);

}
