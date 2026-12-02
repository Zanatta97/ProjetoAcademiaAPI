using ProjetoAcademiaAPI.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Infra.Seed
{
    internal static class GlobalExercises
    {
        public static readonly object[] Data =
            [
            new { Id = 1L, UserId = (Guid?)null, Name = "Supino Reto", MuscleGroup = MuscleGroup.Chest, IsArchived = false }
            //TODO: Adicionar os demais exercícios globais aqui, conforme necessário
            ];
    }
}
