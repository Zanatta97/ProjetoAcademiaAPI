using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProjetoAcademiaAPI.Api.Configuration;
using ProjetoAcademiaAPI.Application.Common;
using ProjetoAcademiaAPI.Application.Features.ApiLogs.Requests;
using ProjetoAcademiaAPI.Application.Features.ApiLogs.Responses;
using ProjetoAcademiaAPI.Application.Features.ApiLogs.UseCases;

namespace ProjetoAcademiaAPI.Api.Controllers
{
    [Route("api/admin/logs")]
    [ApiController]
    [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
    public class ApiLogController : ControllerBase
    {
        /// <summary>
        /// Obtém um log de requisição da API pelo ID.
        /// </summary>
        [HttpGet("{id:long}")]
        [ProducesResponseType<ApiLogResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiLogResponse>> GetById(
            long id,
            [FromServices] GetApiLogByIdUseCase useCase,
            CancellationToken ct)
        {
            return await useCase.ExecuteAsync(id, ct);
        }

        /// <summary>
        /// Retorna os logs de requisições da API, com paginação.
        /// </summary>
        [HttpGet]
        [ProducesResponseType<PagedResponse<ApiLogSummaryResponse>>(StatusCodes.Status200OK)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PagedResponse<ApiLogSummaryResponse>>> List(
            [FromServices] ListApiLogUseCase useCase,
            [FromQuery] ListApiLogsRequest request,
            [FromQuery] PaginationParameters paging,
            CancellationToken ct)
        {
            return await useCase.ExecuteAsync(request, paging, ct);
        }

        /// <summary>
        /// Retorna as configurações de logs da api
        /// </summary>
        [HttpGet("settings")]
        [ProducesResponseType<ApiLogSettingsResponse>(StatusCodes.Status200OK)]
        public ActionResult<ApiLogSettingsResponse> GetSettings(
            [FromServices] GetApiLogSettingsUseCase useCase)
        {
            return useCase.Execute();
        }

        /// <summary>
        /// Atualiza as configurações de log da API.
        /// </summary>
        [HttpPut("settings")]
        [ProducesResponseType<ApiLogSettingsResponse>(StatusCodes.Status200OK)]
        public ActionResult<ApiLogSettingsResponse> Update(
            [FromBody] UpdateApiLogSettingsRequest request,
            [FromServices] UpdateApiLogSettingsUseCase useCase)
        {
            return useCase.Execute(request);
        }

    }
}
