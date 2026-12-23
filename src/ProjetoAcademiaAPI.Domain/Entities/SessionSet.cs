using ProjetoAcademiaAPI.Domain.Common;
using ProjetoAcademiaAPI.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Domain.Entities
{
    public class SessionSet : EntityBase, IUserOwned
    {
        public Guid UserId { get; private set; }
        public long WorkoutSessionId { get; private set; }
        public long ExerciseId { get; private set; }
        public long? PlannedSetId { get; private set; }
        public int Order { get; private set; }
        public SetType SetType { get; private set; }
        public decimal Weight { get; private set; }
        public WeightType WeightType { get; private set; }
        public decimal? WeightKg { get; private set; }
        public int Reps { get; private set; }
        public DateTimeOffset CompletedAt { get; private set; }
        public bool IsPersonalRecord { get; private set; }
        public string? Observations { get; private set; }

        public decimal ComparableLoad => WeightKg ?? Weight;

        private SessionSet() { }

        internal SessionSet(Guid userId, long workoutSessionId, long exerciseId,
                            long? plannedSetId, int order, SetType setType, decimal weight, WeightType weightType,
                            int reps, DateTimeOffset completedAt, string? observations)
        {
            UserId = userId;
            WorkoutSessionId = workoutSessionId;
            ExerciseId = exerciseId;
            PlannedSetId = plannedSetId;
            Order = order;
            SetType = setType;
            Weight = weight;
            WeightType = weightType;
            WeightKg = weightType.ConvertToKg(weight);
            Reps = reps;
            CompletedAt = completedAt;
            Observations = observations;
        }

        public void MarkAsPersonalRecord()
        {
            IsPersonalRecord = true;
        }

    }
}
