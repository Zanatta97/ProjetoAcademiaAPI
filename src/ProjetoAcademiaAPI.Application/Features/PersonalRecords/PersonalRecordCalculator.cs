using ProjetoAcademiaAPI.Domain.Entities;
using ProjetoAcademiaAPI.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.PersonalRecords
{
    public static class PersonalRecordCalculator
    {
        public static void Apply(WorkoutSession session, IReadOnlyDictionary<LoadKey, ExerciseBest> history)
        {
            var bests = history.ToDictionary(kv => kv.Key, kv => kv.Value);

            foreach (var set in session.Sets.Where(s => s.SetType.CountAsVolume()))
            {

                var key = LoadKey.From(set);
                var current = new ExerciseBest(set.ExerciseId, set.ComparableLoad, set.Reps);

                if (!bests.TryGetValue(key, out var best))
                {
                    bests[key] = current;
                    continue;
                }

                if (current.Load > best.Load || (current.Load == best.Load && current.Reps > best.Reps))
                {
                    set.MarkAsPersonalRecord();
                    bests[key] = current;
                }

            }
        }
    }
}
