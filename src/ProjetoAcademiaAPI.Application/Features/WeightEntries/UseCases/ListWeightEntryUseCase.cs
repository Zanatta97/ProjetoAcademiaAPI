using ProjetoAcademiaAPI.Application.Common;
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
        public async Task<PagedResponse<WeightEntryResponse>> ExecuteAsync(PaginationParameters paging, CancellationToken ct)
        {
            var page = await repository.ListAsync(paging, ct);

            return page.Map(e => e.ToResponse());
        }
    }
}
