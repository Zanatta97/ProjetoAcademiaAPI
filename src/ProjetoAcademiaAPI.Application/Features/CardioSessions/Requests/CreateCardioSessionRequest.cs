using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.CardioSessions.Requests
{
    public sealed record CreateCardioSessionRequest(
        Guid ClientId,
        DateTimeOffset StartedAt,
        DateTimeOffset FinishedAt
    );
}
