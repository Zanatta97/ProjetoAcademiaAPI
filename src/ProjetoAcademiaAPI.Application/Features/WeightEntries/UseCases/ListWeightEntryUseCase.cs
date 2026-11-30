using ProjetoAcademiaAPI.Application.Features.WeightEntries.Mappings;
using ProjetoAcademiaAPI.Application.Features.WeightEntries.Responses;
using ProjetoAcademiaAPI.Application.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.WeightEntries.UseCases
{
    public sealed class ListWeightEntryUseCase(IWeightEntryRepository repository)
    {
        public async Task<IEnumerable<WeightEntryResponse>> ExecuteAsync(CancellationToken ct)
        {
            var entries = await repository.GetAllAsync(ct);

            return entries.Select(e => e.ToResponse());
        }
    }
}
