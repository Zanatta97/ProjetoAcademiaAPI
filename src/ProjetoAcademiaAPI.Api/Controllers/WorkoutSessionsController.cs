using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProjetoAcademiaAPI.Application.Common;
using ProjetoAcademiaAPI.Application.Features.WorkoutSessions.Requests;
using ProjetoAcademiaAPI.Application.Features.WorkoutSessions.Responses;
using ProjetoAcademiaAPI.Application.Features.WorkoutSessions.UseCases;

namespace ProjetoAcademiaAPI.Api.Controllers
{
    [Route("api/workout-sessions")]
    [ApiController]
    public class WorkoutSessionsController : ControllerBase
    {

        /// <summary>
        /// Retorna uma sessão de treino com os exercícios e as séries realizadas.
        /// </summary>
        [HttpGet("{id:long}")]
        [ProducesResponseType<WorkoutSessionResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<WorkoutSessionResponse>> GetById(
            long id,
            [FromServices] GetWorkoutSessionUseCase useCase,
            CancellationToken ct)
        {
            return await useCase.ExecuteAsync(id, ct);
        }

        /// <summary>
        /// Cria uma sessão de treino com os exercícios e as séries realizadas.
        /// </summary>
        [HttpPost]
        [ProducesResponseType<WorkoutSessionResponse>(StatusCodes.Status201Created)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<WorkoutSessionResponse>> Create(
            [FromBody] CreateWorkoutSessionRequest request,
            [FromServices] CreateWorkoutSessionUseCase useCase,
            CancellationToken ct
            )
        {
            var response = await useCase.ExecuteAsync(request, ct);
            return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
        }

        /// <summary>
        /// Retorna todas as sessões de treino.
        /// </summary>
        [HttpGet]
        [ProducesResponseType<PagedResponse<WorkoutSessionResponse>>(StatusCodes.Status200OK)]
        public async Task<ActionResult<PagedResponse<WorkoutSessionResponse>>> List(
            [FromQuery] PaginationParameters paging,
            [FromServices] ListWorkoutSessionUseCase useCase,
            CancellationToken ct)
        {
            return await useCase.ExecuteAsync(paging, ct);
        }


    }
}
