using ProjetoAcademiaAPI.Application.Features.ApiLogs.Responses;
using ProjetoAcademiaAPI.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.ApiLogs.UseCases
{
    public sealed class GetApiLogSettingsUseCase(IApiLogSwitch logSwitch)
    {
        // Síncrono de propósito: o estado do log fica em memória, não há I/O para aguardar.
        public ApiLogSettingsResponse Execute()
        {
            return new ApiLogSettingsResponse(logSwitch.IsEnabled);
        }
    }
}
