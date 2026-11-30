using FluentValidation;
using ProjetoAcademiaAPI.Application.Features.UserProfiles.Mappings;
using ProjetoAcademiaAPI.Application.Features.UserProfiles.Requests;
using ProjetoAcademiaAPI.Application.Features.UserProfiles.Responses;
using ProjetoAcademiaAPI.Application.Interfaces;
using ProjetoAcademiaAPI.Application.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.UserProfiles.UseCases
{
    public sealed class GetUserProfileUseCase(IUserProfileRepository repository,
        ICurrentUser currentUser)
    {
        public async Task<UserProfileResponse> ExecuteAsync(CancellationToken ct)
        {
            var profile = await repository.GetByIdReadOnlyAsync(currentUser.UserId, ct);
            if (profile == null)
            {
                throw new KeyNotFoundException("Perfil do usuário não encontrado.");
            }
            return profile.ToResponse();
        }
    }
}
