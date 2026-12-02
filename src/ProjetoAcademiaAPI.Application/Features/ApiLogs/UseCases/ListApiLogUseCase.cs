using FluentValidation;
using ProjetoAcademiaAPI.Application.Common;
using ProjetoAcademiaAPI.Application.Features.ApiLogs.Mappings;
using ProjetoAcademiaAPI.Application.Features.ApiLogs.Requests;
using ProjetoAcademiaAPI.Application.Features.ApiLogs.Responses;
using ProjetoAcademiaAPI.Application.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.ApiLogs.UseCases
{
    public sealed class ListApiLogUseCase(
        IApiLogRepository repository,
        IValidator<ListApiLogsRequest> validator
        )
    {
        public async Task<PagedResponse<ApiLogSummaryResponse>> ExecuteAsync(ListApiLogsRequest request, PaginationParameters paging, CancellationToken ct)
        {
            await validator.ValidateAndThrowAsync(request, ct);

            var page = await repository.ListAsync(
                request.From,
                request.To,
                request.UserId,
                request.Path,
                request.StatusCode,
                request.OnlyErrors,
                paging,
                ct);

            return page.Map(l => l.ToSummaryResponse());
        }
    }
}
