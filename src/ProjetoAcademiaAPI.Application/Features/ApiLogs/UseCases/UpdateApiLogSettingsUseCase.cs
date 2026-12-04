using ProjetoAcademiaAPI.Application.Features.ApiLogs.Requests;
using ProjetoAcademiaAPI.Application.Features.ApiLogs.Responses;
using ProjetoAcademiaAPI.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.ApiLogs.UseCases
{
    public sealed class UpdateApiLogSettingsUseCase(IApiLogSwitch logSwitch)
    {
        // Síncrono de propósito: o estado do log fica em memória, não há I/O para aguardar.
        // Sem validator: o request só tem um bool, não há valor inválido a rejeitar.
        public ApiLogSettingsResponse Execute(UpdateApiLogSettingsRequest request)
        {
            logSwitch.Set(request.DetailedLoggingEnabled);

            return new ApiLogSettingsResponse(logSwitch.IsEnabled);
        }
    }
}
