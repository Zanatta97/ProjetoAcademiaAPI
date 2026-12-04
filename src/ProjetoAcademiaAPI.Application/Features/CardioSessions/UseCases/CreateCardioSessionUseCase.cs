using FluentValidation;
using ProjetoAcademiaAPI.Application.Features.CardioSessions.Mappings;
using ProjetoAcademiaAPI.Application.Features.CardioSessions.Responses;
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

            var existing = await repository.GetByClientIdAsync(request.ClientId, ct);
            if (existing is not null)
                return existing.ToResponse();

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
                //Envio simultâneo com o mesmo ClientId: o segundo envio gera conflito de chave única no banco.
                //Nesse caso, busca a sessão já salva e retorna.
                var saved = await repository.GetByClientIdAsync(request.ClientId, ct);
                if (saved is null)
                    throw;

                return saved.ToResponse();
            }
            

            return cardioSession.ToResponse();
        }
    }
}
