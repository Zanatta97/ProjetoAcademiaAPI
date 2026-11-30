using ProjetoAcademiaAPI.Application.Interfaces.Repositories;
using ProjetoAcademiaAPI.Domain.Common;
using ProjetoAcademiaAPI.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.WeightEntries.UseCases
{
    public sealed class DeleteWeightEntryUseCase(IWeightEntryRepository repository,
        IUnitOfWork unitOfWork)
    {
        public async Task ExecuteAsync(long entryId, CancellationToken ct)
        {
            var existingEntry = await repository.GetByIdAsync(entryId, ct)
                ?? throw new NotFoundException(Messages.WeightEntryNotFound);

            repository.Delete(existingEntry);

            await unitOfWork.SaveChangesAsync(ct);
        } 
    }
}
