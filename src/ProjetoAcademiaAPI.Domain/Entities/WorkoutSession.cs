using ProjetoAcademiaAPI.Domain.Common;
using ProjetoAcademiaAPI.Domain.Enums;
using ProjetoAcademiaAPI.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Domain.Entities
{
    public class WorkoutSession : EntityBase, IUserOwned
    {
        private readonly List<SessionSet> _sets = [];
        public Guid UserId { get; private set; }
        // ID do cliente associado à sessão de treino.
        public Guid ClientId { get; private set; }
        public long WorkoutId { get; private set; }
        //Usado DateTimeOffset para armazenar a data e hora de início da sessão de treino, incluindo o fuso horário.
        public DateTimeOffset StartedAt { get; private set; }
        public DateTimeOffset FinishedAt { get; private set; }
        public int DurationSeconds { get; private set; }
        public decimal TotalVolumeKg { get; private set; }
        public string? Observations { get; private set; }

        private WorkoutSession() { }
        
        public IReadOnlyCollection<SessionSet> Sets => _sets;

        public static WorkoutSession Register(Guid userId,
                                              Guid clientId,
                                              long workoutId,
                                              DateTimeOffset startedAt,
                                              DateTimeOffset finishedAt,
                                              string? observations)
        {

            if (startedAt > finishedAt)
            {
                throw new DomainException(Messages.StartTimeCannotBeAfterEndTime);
            }


            return new WorkoutSession
            {
                UserId = userId,
                ClientId = clientId,
                WorkoutId = workoutId,
                StartedAt = startedAt,
                FinishedAt = finishedAt,
                DurationSeconds = (int)(finishedAt - startedAt).TotalSeconds,
                Observations = observations
            };
        }

        /// <summary>
        /// Adiciona a série realizada à sessão de treino e atualiza o volume total se aplicável.
        /// </summary>
        /// <remarks>Atualiza o volume total quando o tipo da série conta para o volume.</remarks>
        /// <param name="exerciseId">O identificador do exercício.</param>
        /// <param name="plannedSetId">O identificador da série planejada, se aplicável.</param>
        /// <param name="setType">O tipo da série.</param>
        /// <param name="weightKg">O peso executado, em quilogramas.</param>
        /// <param name="reps">O número de repetições concluídas.</param>
        /// <param name="completedAt">A data e hora em que a série foi concluída.</param>
        /// <param name="observations">Observações sobre a série.</param>
        /// <returns>Retorna a série adicionada.</returns>
        public SessionSet AddSet(long exerciseId, long? plannedSetId, SetType setType, decimal weight, WeightType weightType,
                                 int reps, DateTimeOffset completedAt, string? observations)
        {
            var set = new SessionSet(UserId, Id, exerciseId, plannedSetId, _sets.Count + 1, setType, weight, weightType, reps, completedAt, observations);

            _sets.Add(set);

            if (setType.CountAsVolume())
                TotalVolumeKg += weightType.ToVolumeKg(weight) * reps;

            return set;
        }
    }
}
