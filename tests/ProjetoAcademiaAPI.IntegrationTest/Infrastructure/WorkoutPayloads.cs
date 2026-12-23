namespace ProjetoAcademiaAPI.IntegrationTest.Infrastructure
{
    /// <summary>
    /// Único ponto que monta o corpo de ficha. Se o contrato mudar, só este arquivo muda.
    /// </summary>
    internal static class WorkoutPayloads
    {
        /// <summary>Exercícios globais que vêm da migration de seed.</summary>
        public const long BenchPressId = 1;
        public const string BenchPressName = "Supino Reto";
        public const long PullUpId = 13;

        public static object Workout(string name, params object[] exercises) =>
            new { name, observations = (string?)null, daysOfWeek = "Monday, Thursday", exercises };

        public static object Exercise(long exerciseId, int? restSeconds = 90, params object[] plannedSets) =>
            new
            {
                exerciseId,
                restSeconds,
                plannedSets = plannedSets.Length > 0 ? plannedSets : [PlannedSet()]
            };

        public static object PlannedSet(
            string setType = "Working", int quantity = 3, int targetRepsMin = 8, int? targetRepsMax = null, int[]? dropTargetReps = null) =>
            new { quantity, setType, targetRepsMin, targetRepsMax, dropTargetReps };
    }
}
