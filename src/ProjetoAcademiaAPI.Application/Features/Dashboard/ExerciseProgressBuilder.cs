using ProjetoAcademiaAPI.Application.Common;
using ProjetoAcademiaAPI.Application.Features.Dashboard.Responses;
using ProjetoAcademiaAPI.Domain.Entities;
using ProjetoAcademiaAPI.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.Dashboard
{
    /// <summary>
    /// Monta a evolução de um exercício: um ponto por dia, com a melhor série daquele dia.
    /// </summary>
    public static class ExerciseProgressBuilder
    {
        /// <summary>
        /// Agrupa as séries pelo dia local do usuário e mantém a melhor de cada dia.
        /// A melhor série é a de maior carga; com a mesma carga, a de mais repetições; persistindo
        /// o empate, a de maior Id (a registrada por último).
        /// </summary>
        /// <remarks>
        /// O dia é calculado no fuso do perfil, não em UTC: um treino às 22h em São Paulo pertence
        /// ao dia em que foi feito, mesmo já sendo o dia seguinte em UTC.
        /// </remarks>
        /// <param name="sets">As séries de um único exercício. Em geral, a melhor de cada sessão.</param>
        /// <param name="tz">O fuso do usuário.</param>
        /// <returns>Um ponto por dia, em ordem cronológica. Lista vazia quando não há séries.</returns>
        public static IReadOnlyList<ExerciseProgressResponse> BuildProgress(
            IEnumerable<SessionSet> sets,
            TimeZoneInfo tz)
        {
            return sets
                .GroupBy(s => new
                {
                    Date = DateTimeConversionHelper.ToLocalDate(s.CompletedAt, tz),
                    IsPlate = s.WeightType == WeightType.Plate
                })
                .Select(day =>
                {
                    var best = day
                        .OrderByDescending(s => s.ComparableLoad)
                        .ThenByDescending(s => s.Reps)
                        .ThenByDescending(s => s.Id)
                        .First();

                    return new ExerciseProgressResponse(day.Key.Date, best.Reps, best.Weight, best.WeightType, best.WeightKg);
                })
                .OrderBy(p => p.RecordedDate)
                .ToList();
        }
    }
}
