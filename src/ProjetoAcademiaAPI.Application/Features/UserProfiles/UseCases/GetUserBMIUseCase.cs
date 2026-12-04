using ProjetoAcademiaAPI.Application.Features.UserProfiles.Responses;
using ProjetoAcademiaAPI.Application.Interfaces;
using ProjetoAcademiaAPI.Application.Interfaces.Repositories;
using ProjetoAcademiaAPI.Domain.Common;
using ProjetoAcademiaAPI.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.UserProfiles.UseCases
{
    public sealed class GetUserBMIUseCase(
        ICurrentUser currentUser,
        IUserProfileRepository userProfiles,
        IWeightEntryRepository weightEntries
        )
    {
        public async Task<UserProfileBMIResponse> ExecuteAsync(CancellationToken ct)
        {
            var userProfile = await userProfiles.GetByIdReadOnlyAsync(currentUser.UserId, ct);

            if (userProfile is null)
            {
                throw new NotFoundException(Messages.UserProfileNotFound);
            }

            var lastWeightEntry = await weightEntries.GetLastWeightEntryAsync(ct);

            if (lastWeightEntry is null)
            {
                throw new NotFoundException(Messages.NoWeightEntriesFound);
            }

            if (!userProfile.HeightCm.HasValue || userProfile.HeightCm.Value <= 0)
            {
                throw new InvalidOperationException(Messages.UserHeightNotSet);
            }

            //Altera a altura de centímetros para metros, para o cálculo do IMC
            decimal heightInMeters = userProfile.HeightCm.Value / 100m;

            //Calcula o IMC: peso (kg) / (altura * altura)
            decimal bmi = lastWeightEntry.WeightKg / (heightInMeters * heightInMeters);
            
            return new UserProfileBMIResponse(
                LastWeightDate: lastWeightEntry.EntryDate,
                LastWeightKg: lastWeightEntry.WeightKg,
                BMI: Math.Round(bmi, 2)
                );
        }
    }
}
