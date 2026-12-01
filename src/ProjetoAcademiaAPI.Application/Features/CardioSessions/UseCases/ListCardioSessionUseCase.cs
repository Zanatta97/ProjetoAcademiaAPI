using ProjetoAcademiaAPI.Application.Features.CardioSessions.Mappings;
using ProjetoAcademiaAPI.Application.Features.CardioSessions.Reponses;
using ProjetoAcademiaAPI.Application.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.CardioSessions.UseCases
{
    public sealed class ListCardioSessionUseCase(ICardioSessionRepository repository)
    {
        public async Task<IEnumerable<CardioSessionResponse>> ExecuteAsync(CancellationToken ct)
        {
            var cardioSessions = await repository.GetAllAsync(ct);
            return cardioSessions.Select(cs => cs.ToResponse());
        }
    }
}
