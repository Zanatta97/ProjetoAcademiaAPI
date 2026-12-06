using ProjetoAcademiaAPI.Application.Features.CardioSessions.Mappings;
using ProjetoAcademiaAPI.Application.Features.CardioSessions.Responses;
using ProjetoAcademiaAPI.Application.Interfaces.Repositories;
using ProjetoAcademiaAPI.Domain.Common;
using ProjetoAcademiaAPI.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.CardioSessions.UseCases
{
    public sealed class GetCardioSessionUseCase(ICardioSessionRepository repository)
    {
        public async Task<CardioSessionResponse> ExecuteAsync(long id, CancellationToken ct)
        {
            var cardioSession = await repository.GetByIdReadOnlyAsync(id, ct)
                ?? throw new NotFoundException(Messages.CardioSessionNotFound);

            return cardioSession.ToResponse();
        }
    }
}
