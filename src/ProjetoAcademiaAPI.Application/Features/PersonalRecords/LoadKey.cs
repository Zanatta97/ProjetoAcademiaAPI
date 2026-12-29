using ProjetoAcademiaAPI.Domain.Entities;
using ProjetoAcademiaAPI.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.PersonalRecords
{
    public readonly record struct LoadKey(long ExerciseId, bool IsPlate)
    {
        public static LoadKey From(SessionSet set) =>
            new(set.ExerciseId, set.WeightType == WeightType.Plate);
    }
}
