using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProjetoAcademiaAPI.Application.Common;
using ProjetoAcademiaAPI.Application.Features.WeightEntries.Requests;
using ProjetoAcademiaAPI.Application.Features.WeightEntries.Responses;
using ProjetoAcademiaAPI.Application.Features.WeightEntries.UseCases;

namespace ProjetoAcademiaAPI.Api.Controllers
{
    [Route("api/weight-entries")]
    [ApiController]
    public class WeightEntriesController : ControllerBase
    {

        /// <summary>
        /// Retorna um registro de peso específico do usuário autenticado.
        /// </summary>
        [HttpGet("{id:long}")]
        [ProducesResponseType<WeightEntryResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<WeightEntryResponse>> GetById(
            long id,
            [FromServices] GetWeightEntryUseCase useCase,
            CancellationToken ct)
        {
            return await useCase.ExecuteAsync(id, ct);
        }

        /// <summary>
        /// Retorna uma lista paginada de registros de peso do usuário autenticado.
        /// </summary>
        [HttpGet]
        [ProducesResponseType<PagedResponse<WeightEntryResponse>>(StatusCodes.Status200OK)]
        public async Task<ActionResult<PagedResponse<WeightEntryResponse>>> List(
            [FromQuery] PaginationParameters paging,
            [FromServices] ListWeightEntryUseCase useCase,
            CancellationToken ct)
        {
            return await useCase.ExecuteAsync(paging, ct);
        }

        /// <summary>
        /// Cria um novo registro de peso para o usuário autenticado.
        /// </summary>
        [HttpPost]
        [ProducesResponseType<WeightEntryResponse>(StatusCodes.Status201Created)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<WeightEntryResponse>> Create(
            [FromBody] WeightEntryRequest request,
            [FromServices] CreateWeightEntryUseCase useCase,
            CancellationToken ct)
        {
            var response = await useCase.ExecuteAsync(request, ct);
            return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
        }


        /// <summary>
        /// Exclui um registro de peso específico do usuário autenticado.
        /// </summary>
        [HttpDelete("{id:long}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(
            long id,
            [FromServices] DeleteWeightEntryUseCase useCase,
            CancellationToken ct)
        {
            await useCase.ExecuteAsync(id, ct);
            return NoContent();
        }
    }
}
