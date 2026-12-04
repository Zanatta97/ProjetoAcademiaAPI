using ProjetoAcademiaAPI.Application.Features.CardioSessions.Responses;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.CardioSessions.Mappings
{
    public static class CardioSessionMapping
    {
        public static CardioSessionResponse ToResponse(this Domain.Entities.CardioSession cardioSession) => new(
            cardioSession.Id,
            cardioSession.StartedAt,
            cardioSession.FinishedAt
            );
    }
}
