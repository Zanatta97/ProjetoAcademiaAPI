using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.CardioSessions.Reponses
{
    public sealed record CardioSessionResponse(
        DateTimeOffset StartedAt,
        DateTimeOffset FinishedAt
        );

}
