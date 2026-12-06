using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProjetoAcademiaAPI.Application.Features.Dashboard.Requests;
using ProjetoAcademiaAPI.Application.Features.Dashboard.Responses;
using ProjetoAcademiaAPI.Application.Features.Dashboard.UseCases;

namespace ProjetoAcademiaAPI.Api.Controllers
{
    [Route("api/dashboard")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        /// <summary>
        /// Retorna o dashboard semanal do usuário logado.
        /// </summary>
        [HttpGet("weekly")]
        [ProducesResponseType<WeeklyDashboardResponse>(StatusCodes.Status200OK)]
        public async Task<ActionResult<WeeklyDashboardResponse>> GetWeeklyDashboard(
            [FromQuery] GetWeeklyDashboardRequest request,
            [FromServices] GetWeeklyDashboardUseCase useCase,
            CancellationToken ct)
        {
            return await useCase.ExecuteAsync(request, ct);
        }

        /// <summary>
        /// Retorna o progresso dos exercícios do usuário logado.
        /// </summary>
        [HttpGet("progress")]
        [ProducesResponseType<IEnumerable<GetExercisesProgressResponse>>(StatusCodes.Status200OK)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IEnumerable<GetExercisesProgressResponse>>> GetExerciseProgress(
            [FromQuery] GetAllExercisesProgressRequest request,
            [FromServices] GetAllExercisesProgressUseCase useCase,
            CancellationToken ct)
        {
            var response = await useCase.ExecuteAsync(request, ct);
            return response.ToList();
        }
    }
}
