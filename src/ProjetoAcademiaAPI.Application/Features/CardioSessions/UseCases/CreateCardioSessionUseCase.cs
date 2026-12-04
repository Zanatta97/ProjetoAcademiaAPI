using FluentValidation;
using ProjetoAcademiaAPI.Application.Features.CardioSessions.Mappings;
using ProjetoAcademiaAPI.Application.Features.CardioSessions.Reponses;
using ProjetoAcademiaAPI.Application.Features.CardioSessions.Requests;
using ProjetoAcademiaAPI.Application.Interfaces;
using ProjetoAcademiaAPI.Application.Interfaces.Repositories;
using ProjetoAcademiaAPI.Domain.Exceptions;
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
                request.ClientId,
                request.StartedAt,
                request.FinishedAt
                );

            repository.Add(cardioSession);

            try
            {
                await unitOfWork.SaveChangesAsync(ct);
            }
            catch (ConflictException)
            {
                var savedCardioSession = await repository.GetByIdAsync(cardioSession.Id, ct);
                if (savedCardioSession is null)
                    throw;
            }
            

            return cardioSession.ToResponse();
        }
    }
}
