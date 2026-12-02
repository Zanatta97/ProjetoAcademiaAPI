using ProjetoAcademiaAPI.Application.Features.CardioSessions.Reponses;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.CardioSessions.Mappings
{
    public static class CardioSessionMapping
    {
        public static CardioSessionResponse ToResponse(this Domain.Entities.CardioSession cardioSession) => new(
            cardioSession.StartedAt,
            cardioSession.FinishedAt
            );
    }
}
