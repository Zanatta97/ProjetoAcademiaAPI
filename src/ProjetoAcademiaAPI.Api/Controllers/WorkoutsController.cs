using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProjetoAcademiaAPI.Application.Features.Workouts.Requests;
using ProjetoAcademiaAPI.Application.Features.Workouts.Responses;
using ProjetoAcademiaAPI.Application.Features.Workouts.UseCases;

namespace ProjetoAcademiaAPI.Api.Controllers
{
    [Route("api/workouts")]
    [ApiController]
    public class WorkoutsController : ControllerBase
    {

        /// <summary>
        /// Retorna uma ficha de treino com os exercícios e as séries planejadas.
        /// </summary>
        [HttpGet("{id:long}")]
        [ProducesResponseType<WorkoutResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<WorkoutResponse>> GetById(
            long id,
            [FromServices] GetWorkoutByIdUseCase useCase,
            CancellationToken ct)
        {
            return await useCase.ExecuteAsync(id, ct);
        }

        /// <summary>
        /// Retorna todas as fichas de treino cadastradas, com a opção de incluir ou não as fichas arquivadas.
        /// </summary>
        [HttpGet]
        [ProducesResponseType<IEnumerable<WorkoutSummaryResponse>>(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<WorkoutSummaryResponse>>> List(
            [FromServices] ListWorkoutsUseCase useCase,
            [FromQuery] bool includeArchived = false,
            CancellationToken ct = default)
        {
            var workouts = await useCase.ExecuteAsync(includeArchived, ct);
            return workouts.ToList();
        }

        /// <summary>
        /// Cria uma ficha de treino com os exercícios e as séries planejadas.
        /// </summary>
        [HttpPost]
        [ProducesResponseType<WorkoutResponse>(StatusCodes.Status201Created)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<WorkoutResponse>> Create(
            [FromBody] CreateWorkoutRequest request,
            [FromServices] CreateWorkoutUseCase useCase,
            CancellationToken ct
            )
        {
            var response = await useCase.ExecuteAsync(request, ct);
            return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
        }


        /// <summary>
        /// Atualiza uma ficha de treino existente com os novos dados fornecidos.
        /// </summary>
        [HttpPut("{id:long}")]
        [ProducesResponseType<WorkoutResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<WorkoutResponse>> Update(
            long id,
            [FromBody] UpdateWorkoutRequest request,
            [FromServices] UpdateWorkoutUseCase useCase,
            CancellationToken ct)
        {
            return await useCase.ExecuteAsync(id, request, ct);
        }


        /// <summary>
        /// Arquiva uma ficha de treino existente.
        /// </summary>
        [HttpPost("{id:long}/archive")]
        [ProducesResponseType<WorkoutResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<WorkoutResponse>> Archive(
            long id,
            [FromServices] ArchiveWorkoutUseCase useCase,
            CancellationToken ct)
        {
            return await useCase.ExecuteAsync(id, ct);
        }

        /// <summary>
        /// Desarquiva uma ficha de treino existente.
        /// </summary>
        [HttpPost("{id:long}/unarchive")]
        [ProducesResponseType<WorkoutResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<WorkoutResponse>> Unarchive(
            long id,
            [FromServices] UnarchiveWorkoutUseCase useCase,
            CancellationToken ct)
        {
            return await useCase.ExecuteAsync(id, ct);
        }

        // WorkoutsController
        /// <summary>Retorna, por exercício, as séries da última vez em que ele foi feito neste treino.</summary>
        [HttpGet("{id:long}/last-performance")]
        [ProducesResponseType<IEnumerable<LastPerformanceResponse>>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<LastPerformanceResponse>>> GetLastPerformance(
            long id, [FromServices] GetLastPerformanceUseCase useCase, CancellationToken ct)
        {
            var response = await useCase.ExecuteAsync(id, ct);
            return response.ToList();
        }
    }
}
