using ProjetoAcademiaAPI.Application.Features.Workouts.Requests;
using ProjetoAcademiaAPI.Domain.Entities;
using ProjetoAcademiaAPI.Domain.Enums;

namespace ProjetoAcademiaAPI.UnitTests.Helpers
{
    /// <summary>
    /// Único ponto do projeto que constrói <see cref="WorkoutExerciseRequest"/> e chama
    /// <see cref="Workout.AddExercise"/>. Se a assinatura deles mudar, só este arquivo muda.
    /// </summary>
    internal static class WorkoutTestBuilder
    {
        public static Workout NewWorkout(Guid? userId = null, string name = "Treino A") =>
            new(userId ?? Guid.NewGuid(), name, DaysOfWeek.Monday, null);

        public static WorkoutExercise AddExerciseTo(Workout workout, long exerciseId, int? restSeconds = null) =>
            workout.AddExercise(exerciseId, restSeconds, observations: null);

        public static WorkoutExerciseRequest NewExerciseRequest(
            long exerciseId = 1,
            int? restSeconds = 90,
            params PlannedSetRequest[] plannedSets) =>
            new(exerciseId, restSeconds, Observations: null, plannedSets);

        public static PlannedSetRequest NewPlannedSetRequest(
            int quantity = 3,
            SetType setType = SetType.Working,
            int targetRepsMin = 8,
            int? targetRepsMax = null,
            int[]? dropTargetReps = null) =>
            new(quantity, setType, targetRepsMin, targetRepsMax, dropTargetReps);
    }
}
