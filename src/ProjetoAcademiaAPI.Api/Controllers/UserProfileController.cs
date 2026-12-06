using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProjetoAcademiaAPI.Application.Features.UserProfiles.Requests;
using ProjetoAcademiaAPI.Application.Features.UserProfiles.Responses;
using ProjetoAcademiaAPI.Application.Features.UserProfiles.UseCases;

namespace ProjetoAcademiaAPI.Api.Controllers
{
    [Route("api/profile")]
    [ApiController]
    public class UserProfileController : ControllerBase
    {
        /// <summary>
        /// Retorna o perfil do usuário logado, com informações como nome, email e data de nascimento.
        /// </summary>
        [HttpGet]
        [ProducesResponseType<UserProfileResponse>(StatusCodes.Status200OK)]
        public async Task<ActionResult<UserProfileResponse>> GetProfile(
            [FromServices] GetUserProfileUseCase useCase,
            CancellationToken ct)
        {
            return await useCase.ExecuteAsync(ct);
        }

        /// <summary>
        /// Atualiza o perfil do usuário logado, se não existe, cria.
        /// </summary>
        [HttpPut]
        [ProducesResponseType<UserProfileResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<UserProfileResponse>> UpdateProfile(
            [FromServices] UpsertUserProfileUseCase useCase,
            [FromBody] UpsertUserProfileRequest request,
            CancellationToken ct)
        {
            var response = await useCase.ExecuteAsync(request, ct);
            return response;
        }

        /// <summary>
        /// Retorna o IMC do usuário logado.
        /// </summary>
        [HttpGet("bmi")]
        [ProducesResponseType<UserProfileBMIResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<UserProfileBMIResponse>> GetBmi(
            [FromServices] GetUserBMIUseCase useCase,
            CancellationToken ct)
        {
            return await useCase.ExecuteAsync(ct);
        }
    }
}
