using FluentValidation;
using ProjetoAcademiaAPI.Application.Features.UserProfiles.Mappings;
using ProjetoAcademiaAPI.Application.Features.UserProfiles.Requests;
using ProjetoAcademiaAPI.Application.Features.UserProfiles.Responses;
using ProjetoAcademiaAPI.Application.Features.UserProfiles.Validators;
using ProjetoAcademiaAPI.Application.Interfaces;
using ProjetoAcademiaAPI.Application.Interfaces.Repositories;
using ProjetoAcademiaAPI.Domain.Common;
using ProjetoAcademiaAPI.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.UserProfiles.UseCases
{
    public sealed class UpsertUserProfileUseCase(IUserProfileRepository repository,
        IUnitOfWork unitOfWork,
        ICurrentUser currentUser,
        IValidator<UpsertUserProfileRequest> validator)
    {
        public async Task<UserProfileResponse> ExecuteAsync(UpsertUserProfileRequest request, CancellationToken ct)
        {
            await validator.ValidateAndThrowAsync(request, ct);

            //Busca a entidade rastrada para as alterações depois
            var profile = await repository.GetByIdAsync(currentUser.UserId, ct);

            //Valida se encotrou, se não cria um novo
            if (profile == null)
            {
                profile = new UserProfile(currentUser.UserId);

                repository.Add(profile);
            }

            //Altera os dados com as informações do request
            profile.Update(
                request.Name,
                request.HeightCm,
                request.WeeklyCardioGoalMinutes,
                request.DefaultRestTimeSeconds,
                request.TimeZone);

            await unitOfWork.SaveChangesAsync(ct); //Salva direto no banco de dados ou um INSERT ou um UPDATE

            //Busca o usuário novamente para garantir a integridade dos dados
            var savedProfile = await repository.GetByIdReadOnlyAsync(currentUser.UserId, ct);

            return savedProfile!.ToResponse();

        }
    }
}
