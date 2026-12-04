using ProjetoAcademiaAPI.Application.Common;
using ProjetoAcademiaAPI.Application.Features.CardioSessions.Mappings;
using ProjetoAcademiaAPI.Application.Features.CardioSessions.Responses;
using ProjetoAcademiaAPI.Application.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.CardioSessions.UseCases
{
    public sealed class ListCardioSessionUseCase(ICardioSessionRepository repository)
    {
        public async Task<PagedResponse<CardioSessionResponse>> ExecuteAsync(PaginationParameters paging, CancellationToken ct)
        {
            var page = await repository.ListAsync(paging, ct);
            return page.Map(cs => cs.ToResponse());
        }
    }
}
