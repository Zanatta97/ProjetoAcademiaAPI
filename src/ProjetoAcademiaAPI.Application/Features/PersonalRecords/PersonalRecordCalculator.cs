using ProjetoAcademiaAPI.Domain.Entities;
using ProjetoAcademiaAPI.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.PersonalRecords
{
    public static class PersonalRecordCalculator
    {
        public static void Apply(WorkoutSession session, IReadOnlyDictionary<long, ExerciseBest> history)
        {
            var bests = history.ToDictionary(kv => kv.Key, kv => kv.Value);

            foreach (var set in session.Sets.Where(s => s.SetType.CountAsVolume()))
            {
                if (!bests.TryGetValue(set.ExerciseId, out var best))
                {
                    bests[set.ExerciseId] = new ExerciseBest(set.ExerciseId, set.WeightKg, set.Reps);
                    continue;
                }

                var isRecord = set.WeightKg > best.WeightKg || (set.WeightKg == best.WeightKg && set.Reps > best.Reps);

                if (isRecord)
                {
                    set.MarkAsPersonalRecord();
                    bests[set.ExerciseId] = new ExerciseBest(set.ExerciseId, set.WeightKg, set.Reps);
                }

            }
        }
    }
}
