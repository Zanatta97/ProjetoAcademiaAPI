using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProjetoAcademiaAPI.Application.Common;
using ProjetoAcademiaAPI.Application.Features.CardioSessions.Responses;
using ProjetoAcademiaAPI.Application.Features.CardioSessions.Requests;
using ProjetoAcademiaAPI.Application.Features.CardioSessions.UseCases;

namespace ProjetoAcademiaAPI.Api.Controllers
{
    [Route("api/cardio-sessions")]
    [ApiController]
    public class CardioSessionsController : ControllerBase
    {

        /// <summary>
        /// Retorna uma sessão de cardio pelo ID.
        /// </summary>
        [HttpGet("{id:long}")]
        [ProducesResponseType<CardioSessionResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CardioSessionResponse>> GetById(
            long id,
            [FromServices] GetCardioSessionUseCase useCase,
            CancellationToken ct)
        {
            return await useCase.ExecuteAsync(id, ct);
        }

        /// <summary>
        /// Retorna a lista de sessões de cardio paginada.
        /// </summary>
        [HttpGet]
        [ProducesResponseType<PagedResponse<CardioSessionResponse>>(StatusCodes.Status200OK)]
        public async Task<ActionResult<PagedResponse<CardioSessionResponse>>> List(
            [FromQuery] PaginationParameters paging,
            [FromServices] ListCardioSessionUseCase useCase,
            CancellationToken ct)
        {
            return await useCase.ExecuteAsync(paging, ct);
        }

        /// <summary>
        /// Cria uma nova sessão de cardio.
        /// </summary>
        [HttpPost]
        [ProducesResponseType<CardioSessionResponse>(StatusCodes.Status201Created)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<CardioSessionResponse>> Create(
            [FromBody] CreateCardioSessionRequest request,
            [FromServices] CreateCardioSessionUseCase useCase,
            CancellationToken ct)
        {
            var response = await useCase.ExecuteAsync(request, ct);
            return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
        }
    }
}
