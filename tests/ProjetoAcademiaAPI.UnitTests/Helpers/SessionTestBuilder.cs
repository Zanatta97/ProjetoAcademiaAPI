using ProjetoAcademiaAPI.Application.Features.WorkoutSessions.Requests;
using ProjetoAcademiaAPI.Domain.Entities;
using ProjetoAcademiaAPI.Domain.Enums;

namespace ProjetoAcademiaAPI.UnitTests.Helpers
{
    /// <summary>
    /// Único ponto que chama <see cref="WorkoutSession.Register"/>, <see cref="WorkoutSession.AddSet"/> e
    /// constrói <see cref="SessionSetRequest"/>. Se a assinatura deles mudar, só este arquivo muda.
    /// </summary>
    internal static class SessionTestBuilder
    {
        /// <summary>Segunda-feira, 10h em UTC (7h em São Paulo).</summary>
        public static readonly DateTimeOffset Start = new(2026, 1, 5, 10, 0, 0, TimeSpan.Zero);

        public static WorkoutSession NewSession(
            DateTimeOffset? startedAt = null, int minutes = 60, long workoutId = 1, Guid? userId = null, Guid? clientId = null)
        {
            var start = startedAt ?? Start;
            return WorkoutSession.Register(
                userId ?? Guid.NewGuid(), clientId ?? Guid.NewGuid(), workoutId, start, start.AddMinutes(minutes), null);
        }

        public static SessionSet AddSetTo(
            WorkoutSession session,
            decimal weight,
            WeightType weightType = WeightType.Kg,
            int reps = 8,
            SetType setType = SetType.Working,
            long exerciseId = 1,
            DateTimeOffset? completedAt = null,
            string? observations = null) =>
            session.AddSet(exerciseId, null, setType, weight, weightType, reps, completedAt ?? session.StartedAt, observations);

        /// <summary>Uma série solta, para o que não depende da sessão.</summary>
        public static SessionSet NewSet(
            decimal weight, WeightType weightType = WeightType.Kg, int reps = 8, DateTimeOffset? completedAt = null) =>
            AddSetTo(NewSession(), weight, weightType, reps, completedAt: completedAt);

        public static SessionSetRequest NewSetRequest(
            decimal? weight = 60,
            WeightType? weightType = WeightType.Kg,
            int reps = 8,
            long exerciseId = 1,
            DateTimeOffset? completedAt = null) =>
            new(exerciseId, null, SetType.Working, weight, weightType, reps, completedAt ?? Start.AddMinutes(5), null);

        public static CreateWorkoutSessionRequest NewSessionRequest(params SessionSetRequest[] sets) =>
            new(Guid.NewGuid(), 1, Start, Start.AddHours(1), null, [.. sets]);
    }
}
