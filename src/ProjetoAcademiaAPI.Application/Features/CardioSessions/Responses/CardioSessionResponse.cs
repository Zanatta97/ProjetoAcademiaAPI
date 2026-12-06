using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.CardioSessions.Responses
{
    public sealed record CardioSessionResponse(
        long Id,
        DateTimeOffset StartedAt,
        DateTimeOffset FinishedAt
        );

}
