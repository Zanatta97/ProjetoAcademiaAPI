using ProjetoAcademiaAPI.Application.Features.ApiLogs.Mappings;
using ProjetoAcademiaAPI.Application.Features.ApiLogs.Responses;
using ProjetoAcademiaAPI.Application.Interfaces.Repositories;
using ProjetoAcademiaAPI.Domain.Common;
using ProjetoAcademiaAPI.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.ApiLogs.UseCases
{
    public sealed class GetApiLogByIdUseCase(IApiLogRepository repository)
    {
        public async Task<ApiLogResponse> ExecuteAsync(long id, CancellationToken ct)
        {
            // Só leitura: o log nunca é alterado pela API, então não precisa de rastreamento.
            var log = await repository.GetByIdReadOnlyAsync(id, ct)
                ?? throw new NotFoundException(Messages.ApiLogNotFound);

            return log.ToResponse();
        }
    }
}
