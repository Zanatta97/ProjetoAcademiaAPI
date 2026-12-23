using ProjetoAcademiaAPI.Application.Features.Workouts.Responses;
using ProjetoAcademiaAPI.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.Workouts.Mappings
{
    public static class WorkoutMappings
    {
        public static WorkoutResponse ToResponse(this Workout workout) => new(
            workout.Id,
            workout.Name,
            workout.Observations,
            workout.DaysOfWeek,
            [.. workout.Exercises.OrderBy(e => e.Order).Select(e => e.ToResponse())]);

        public static WorkoutSummaryResponse ToSummaryResponse(this Workout workout) => new(
            workout.Id,
            workout.Name,
            workout.DaysOfWeek);

        public static WorkoutExerciseResponse ToResponse(this WorkoutExercise item) => new(
            item.Id,
            item.ExerciseId,
            item.Exercise.Name,
            item.Order,
            item.RestSeconds,
            item.Observations,
            [.. item.PlannedSets.OrderBy(s => s.Order).Select(s => s.ToResponse())]);

        public static PlannedSetResponse ToResponse(this PlannedSet set) => new(
            set.Id,
            set.Order,
            set.Quantity,
            set.SetType,
            set.TargetRepsMin,
            set.TargetRepsMax,
            set.DropTargetReps);
    }
}
