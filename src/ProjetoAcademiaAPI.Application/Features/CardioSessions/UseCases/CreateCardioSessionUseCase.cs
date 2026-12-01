using FluentValidation;
using ProjetoAcademiaAPI.Application.Features.CardioSessions.Mappings;
using ProjetoAcademiaAPI.Application.Features.CardioSessions.Reponses;
using ProjetoAcademiaAPI.Application.Features.CardioSessions.Requests;
using ProjetoAcademiaAPI.Application.Interfaces;
using ProjetoAcademiaAPI.Application.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.CardioSessions.UseCases
{
    public sealed class CreateCardioSessionUseCase(
        ICardioSessionRepository repository,
        IUnitOfWork unitOfWork,
        ICurrentUser currentUser,
        IValidator<CreateCardioSessionRequest> validator
        )
    {
        public async Task<CardioSessionResponse> ExecuteAsync(CreateCardioSessionRequest request, CancellationToken ct)
        {
            await validator.ValidateAndThrowAsync(request, ct);
            
            var cardioSession = new Domain.Entities.CardioSession(
                currentUser.UserId,
                request.StartedAt,
                request.FinishedAt
                );

            repository.Add(cardioSession);
            
            await unitOfWork.SaveChangesAsync(ct);
            
            var savedCardioSession = await repository.GetByIdAsync(cardioSession.Id, ct);

            return savedCardioSession!.ToResponse();
        }
    }
}
