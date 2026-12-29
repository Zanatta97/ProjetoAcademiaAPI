namespace ProjetoAcademiaAPI.IntegrationTest.Infrastructure
{
    /// <summary>
    /// Único ponto que monta o corpo de ficha e de sessão. Se o contrato mudar, só este arquivo muda.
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

        /// <summary>O campo só entra no corpo aqui: <see cref="Exercise"/> cobre o app que não o envia.</summary>
        public static object ExerciseWithObservations(long exerciseId, string? observations) =>
            new { exerciseId, restSeconds = 90, observations, plannedSets = new[] { PlannedSet() } };

        /// <summary>
        /// 10h em São Paulo, em janeiro de 2026. O dia 5 é uma segunda-feira: datas fixas no passado
        /// não dependem do dia em que a suíte roda.
        /// </summary>
        public static DateTimeOffset January(int day, int hour = 10, int minute = 0) =>
            new(2026, 1, day, hour, minute, 0, TimeSpan.FromHours(-3));

        public static SetBody Kg(decimal weight, int reps = 8, long exerciseId = BenchPressId) =>
            new(exerciseId, weight, "Kg", reps);

        public static SetBody Lb(decimal weight, int reps = 8, long exerciseId = BenchPressId) =>
            new(exerciseId, weight, "Lb", reps);

        public static SetBody Plate(decimal weight, int reps = 8, long exerciseId = BenchPressId) =>
            new(exerciseId, weight, "Plate", reps);

        /// <summary>
        /// Sessão de 45 minutos. Série sem CompletedAt recebe um, na ordem em que foi informada.
        /// </summary>
        public static SessionBody Session(long workoutId, DateTimeOffset startedAt, params SetBody?[] sets) =>
            new(Guid.NewGuid(), workoutId, startedAt, startedAt.AddMinutes(45), null,
                [.. sets.Select((s, i) => s is null ? null : s with { CompletedAt = s.CompletedAt ?? startedAt.AddMinutes(i + 1) })]);
    }

    /// <summary>Os enums são object para também poder enviar um valor que não existe.</summary>
    internal sealed record SetBody(
        long ExerciseId,
        decimal? Weight,
        object? WeightType,
        int Reps,
        object? SetType = null,
        DateTimeOffset? CompletedAt = null,
        string? Observations = null,
        long? PlannedSetId = null)
    {
        public object SetType { get; init; } = SetType ?? "Working";
    }

    internal sealed record SessionBody(
        Guid ClientId,
        long WorkoutId,
        DateTimeOffset StartedAt,
        DateTimeOffset FinishedAt,
        string? Observations,
        object?[] Sets);
}
