using Microsoft.AspNetCore.Mvc;
using ProjetoAcademiaAPI.Application.Common;
using ProjetoAcademiaAPI.Application.Features.Dashboard.Requests;
using ProjetoAcademiaAPI.Application.Features.Dashboard.Responses;
using ProjetoAcademiaAPI.Application.Features.Dashboard.UseCases;
using ProjetoAcademiaAPI.Application.Features.Exercises.Requests;
using ProjetoAcademiaAPI.Application.Features.Exercises.Responses;
using ProjetoAcademiaAPI.Application.Features.Exercises.UseCases;

namespace ProjetoAcademiaAPI.Api.Controllers
{
    [Route("api/exercises")]
    [ApiController]
    public class ExercisesController : ControllerBase
    {

        /// <summary>
        /// Retorna um exercício específico com base em seu ID.
        /// </summary>
        [HttpGet("{id:long}")]
        [ProducesResponseType<ExerciseResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ExerciseResponse>> GetById(
            long id,
            [FromServices] GetExerciseUseCase useCase,
            CancellationToken ct)
        {
            return await useCase.ExecuteAsync(id, ct);
        }

        /// <summary>
        /// Retorna uma listagem de exercícios com base nos filtros fornecidos, com paginação.
        /// </summary>
        [HttpGet]
        [ProducesResponseType<PagedResponse<ExerciseResponse>>(StatusCodes.Status200OK)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PagedResponse<ExerciseResponse>>> List(
            [FromQuery] ListExercisesRequest request,
            [FromQuery] PaginationParameters paging,
            [FromServices] ListExercisesUseCase useCase,
            CancellationToken ct
            )
        {
            return await useCase.ExecuteAsync(request, paging, ct);
        }

        /// <summary>
        /// Cria um novo exercício.
        /// </summary>
        [HttpPost]
        [ProducesResponseType<ExerciseResponse>(StatusCodes.Status201Created)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ExerciseResponse>> Create(
            [FromBody] CreateExerciseRequest request,
            [FromServices] CreateExerciseUseCase useCase,
            CancellationToken ct)
        {
            var response = await useCase.ExecuteAsync(request, ct);
            return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
        }

        /// <summary>
        /// Atualiza um exercício existente.
        /// </summary>
        [HttpPut("{id:long}")]
        [ProducesResponseType<ExerciseResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ExerciseResponse>> Update(
            long id,
            [FromBody] UpdateExerciseRequest request,
            [FromServices] UpdateExerciseUseCase useCase,
            CancellationToken ct)
        {
            return await useCase.ExecuteAsync(id, request, ct);
        }

        /// <summary>
        /// Arquiva um exercício existente.
        /// </summary>
        [HttpPost("{id:long}/archive")]
        [ProducesResponseType<ExerciseResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ExerciseResponse>> Archive(
            long id,
            [FromServices] ArchiveExerciseUseCase useCase,
            CancellationToken ct)
        {
            return await useCase.ExecuteAsync(id, ct);
        }

        /// <summary>
        /// Desarquiva um exercício existente.
        /// </summary>
        [HttpPost("{id:long}/unarchive")]
        [ProducesResponseType<ExerciseResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ExerciseResponse>> Unarchive(
            long id,
            [FromServices] UnarchiveExerciseUseCase useCase,
            CancellationToken ct)
        {
            return await useCase.ExecuteAsync(id, ct);
        }

        /// <summary>
        /// Retorna o progresso de um exercício no período informado.
        /// </summary>
        [HttpGet("{id:long}/progress")]
        [ProducesResponseType<GetExercisesProgressResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<GetExercisesProgressResponse>> GetProgress(
            long id,
            [FromQuery] GetExerciseProgressRequest request,
            [FromServices] GetExerciseProgressUseCase useCase,
            CancellationToken ct)
        {
            return await useCase.ExecuteAsync(id, request, ct);
        }

    }
}
