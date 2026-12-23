using ProjetoAcademiaAPI.Application.Features.WorkoutSessions.Responses;
using ProjetoAcademiaAPI.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.WorkoutSessions.Mappings
{
    public static class WorkoutSessionMappings
    {
        public static WorkoutSessionResponse ToResponse(this WorkoutSession workoutSession)
        {
            return new WorkoutSessionResponse(workoutSession.Id,
                workoutSession.ClientId,
                workoutSession.WorkoutId,
                workoutSession.StartedAt,
                workoutSession.FinishedAt,
                workoutSession.DurationSeconds,
                workoutSession.TotalVolumeKg,
                workoutSession.Observations,
                [..workoutSession.Sets.OrderBy(o => o.Order).Select(s => s.ToResponse())]
            );
        }

        public static SessionSetResponse ToResponse(this SessionSet sessionSet)
        {
            return new SessionSetResponse(
                sessionSet.WorkoutSessionId,
                sessionSet.ExerciseId,
                sessionSet.PlannedSetId,
                sessionSet.Order,
                sessionSet.SetType,
                sessionSet.Weight,
                sessionSet.WeightType,
                sessionSet.WeightKg,
                sessionSet.Reps,
                sessionSet.CompletedAt,
                sessionSet.Observations,
                sessionSet.IsPersonalRecord
            );
        }
    }
}
