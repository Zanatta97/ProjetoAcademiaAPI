using ProjetoAcademiaAPI.Application.Features.Exercises.Responses;
using ProjetoAcademiaAPI.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.Exercises.Mappings
{
    public static class ExerciseMappings
    {
        public static ExerciseResponse ToResponse(this Exercise exercise)
        {
            return new ExerciseResponse(
                exercise.Id,
                exercise.Name,
                exercise.MuscleGroup,
                exercise.IsArchived,
                exercise.Observations,
                exercise.IsGlobal);
        }
    }
}
