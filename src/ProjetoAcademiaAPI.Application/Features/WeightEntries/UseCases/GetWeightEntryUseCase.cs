using ProjetoAcademiaAPI.Application.Features.WeightEntries.Mappings;
using ProjetoAcademiaAPI.Application.Features.WeightEntries.Responses;
using ProjetoAcademiaAPI.Application.Interfaces;
using ProjetoAcademiaAPI.Application.Interfaces.Repositories;
using ProjetoAcademiaAPI.Domain.Common;
using ProjetoAcademiaAPI.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.WeightEntries.UseCases
{
    public sealed class GetWeightEntryUseCase(
        IWeightEntryRepository repository,
        ICurrentUser currentUser
        )
    {
        public async Task<WeightEntryResponse> ExecuteAsync(long id, CancellationToken ct)
        {
            var weightEntry = await repository.GetByIdAsync(id, ct);

            if (weightEntry is null || weightEntry.UserId != currentUser.UserId)
                throw new NotFoundException(Messages.WeightEntryNotFound);

            return weightEntry.ToResponse();
        }
    }
}
