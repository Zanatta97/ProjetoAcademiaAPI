using ProjetoAcademiaAPI.Application.Common;
using ProjetoAcademiaAPI.Application.Features.WorkoutSessions.Mappings;
using ProjetoAcademiaAPI.Application.Features.WorkoutSessions.Responses;
using ProjetoAcademiaAPI.Application.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.WorkoutSessions.UseCases
{
    public sealed class ListWorkoutSessionUseCase(IWorkoutSessionRepository repository)
    {
        public async Task<PagedResponse<WorkoutSessionResponse>> ExecuteAsync(PaginationParameters paging, CancellationToken ct)
        {
            var page = await repository.ListAsync(paging, ct);
            return page.Map(ws => ws.ToResponse());
        }
    }
}
