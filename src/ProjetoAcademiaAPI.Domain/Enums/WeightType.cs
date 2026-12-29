using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Domain.Enums
{
    public enum WeightType
    {
        Kg,
        Lb,
        Plate
    }

    public static class WeightTypeExtensions
    {
        public const decimal KgPerLb = 0.45359237m;

        /// <summary>Peso estimado de uma placa. Usado só no volume: o valor real varia por máquina.</summary>
        public const decimal EstimatedKgPerPlate = 5m;

        public static decimal? ConvertToKg(this WeightType weightType, decimal value)
        {
            return weightType switch
            {
                WeightType.Kg => value,
                WeightType.Lb => Math.Round(value * KgPerLb, 2, MidpointRounding.AwayFromZero),
                WeightType.Plate => null,
                _ => throw new ArgumentOutOfRangeException(nameof(weightType))
            };
        }

        /// <summary>
        /// Carga em kg para o cálculo de volume. Diferente de ConvertToKg, estima o peso da placa.
        /// </summary>
        public static decimal ToVolumeKg(this WeightType weightType, decimal value) =>
            weightType.ConvertToKg(value) ?? value * EstimatedKgPerPlate;
    }
}
