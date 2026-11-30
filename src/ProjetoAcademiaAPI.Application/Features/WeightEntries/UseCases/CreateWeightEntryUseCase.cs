using FluentValidation;
using ProjetoAcademiaAPI.Application.Features.WeightEntries.Mappings;
using ProjetoAcademiaAPI.Application.Features.WeightEntries.Requests;
using ProjetoAcademiaAPI.Application.Features.WeightEntries.Responses;
using ProjetoAcademiaAPI.Application.Interfaces;
using ProjetoAcademiaAPI.Application.Interfaces.Repositories;
using ProjetoAcademiaAPI.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.WeightEntries.UseCases
{
    public sealed class CreateWeightEntryUseCase(IWeightEntryRepository repository,
        IUnitOfWork unitOfWork,
        ICurrentUser currentUser,
        IValidator<WeightEntryRequest> validator)
    {
        public async Task<WeightEntryResponse> ExecuteAsync(WeightEntryRequest request, CancellationToken ct)
        {
            await validator.ValidateAndThrowAsync(request, ct);

            var entry = new WeightEntry(currentUser.UserId, request.EntryDate, request.Weight);

            repository.Add(entry);

            await unitOfWork.SaveChangesAsync(ct);

            var savedEntry = await repository.GetByIdAsync(entry.Id, ct);

            return savedEntry!.ToResponse();
        }
    }
}
