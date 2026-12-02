using ProjetoAcademiaAPI.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Domain.Entities
{
    public class CardioSession : EntityBase, IUserOwned
    {
        public Guid UserId { get; internal set; }
        public Guid ClientId { get; internal set; }
        public DateTimeOffset StartedAt { get; internal set; }
        public DateTimeOffset FinishedAt { get; internal set; }
        public int DurationSeconds { get; internal set; }

        private CardioSession() { }

        public CardioSession(Guid userId, Guid clientId, DateTimeOffset startTime, DateTimeOffset endTime)
        {
            UserId = userId;
            ClientId = clientId;
            StartedAt = startTime;
            FinishedAt = endTime;
            DurationSeconds = (int)(FinishedAt - StartedAt).TotalSeconds;
        }

    }
}
