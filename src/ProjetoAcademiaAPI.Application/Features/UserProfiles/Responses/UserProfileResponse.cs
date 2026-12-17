using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.UserProfiles.Responses
{
    /// <summary>
    /// Representa os dados do perfil do usuário retornados pela API.
    /// </summary>
    /// <param name="UserId">O Identificador único do usuário.</param>
    /// <param name="HeightCm">A altura do usuário em centímetros, ou <see langword="null"/> se desconhecida.</param>
    /// <param name="WeeklyCardioGoalMinutes">O objetivo semanal de cardio do usuário em minutos.</param>
    /// <param name="DefaultRestTimeSeconds">O tempo padrão de descanso em segundos.</param>
    /// <param name="TimeZone">O identificador do fuso horário do usuário.</param>
    public sealed record UserProfileResponse(
        Guid UserId,
        string? Name,
        int? HeightCm,
        int WeeklyCardioGoalMinutes,
        int DefaultRestTimeSeconds,
        string TimeZone);
}
