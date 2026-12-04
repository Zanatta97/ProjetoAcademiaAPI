using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Common
{
    public static class DateTimeConversionHelper
    {
        /// <summary>
        /// Retorna a segunda-feira da semana que contém a data especificada.
        /// A semana é considerada como começando na segunda-feira e terminando no domingo.
        /// </summary>
        /// <param name="date">A data para a qual determinar a segunda-feira.</param>
        /// <returns>A segunda-feira da semana que contém a data especificada.</returns>
        public static DateOnly MondayOf(DateOnly date)
        {
            //Semana começa no domingo (0) no C# e no .NET
            //Então para obter a segunda-feira, Adicionamos 6 ao valor do dia,
            //e como na segunda (1) somando os seis ficariam 7
            //ao buscar somente o resto da divisão por 7,
            //teremos o valor correto para subtrair do dia informado.
            //Exemplo: Se o dia informado for uma segunda-feira (1), então 1 + 6 = 7, e 7 % 7 = 0,
            //então subtraímos 0 do dia informado, permanecendo na segunda-feira.
            return date.AddDays(-(((int)date.DayOfWeek + 6) % 7));
        }

        /// <summary>
        /// Pega a data atual no fuso horário especificado.
        /// </summary>
        /// <param name="tz">O fuso horário usado para determinar a data atual.</param>
        /// <returns>A data atual no fuso horário especificado.</returns>
        public static DateOnly Today(TimeZoneInfo tz)
        {
            return ToLocalDate(DateTimeOffset.UtcNow, tz);
        }

        /// <summary>
        /// Converte uma data e hora para a data local correspondente no fuso horário especificado.
        /// </summary>
        /// <param name="date">A data e hora a ser convertida.</param>
        /// <param name="tz">O fuso horário usado para a conversão.</param>
        /// <returns>A data local correspondente a <paramref name="date"/> no fuso horário <paramref name="tz"/>.</returns>
        public static DateOnly ToLocalDate(DateTimeOffset date, TimeZoneInfo tz)
        {
            return DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(date, tz).DateTime);
        }

        /// <summary>
        /// Pega o início do dia (00:00) em UTC para a data especificada, considerando o fuso horário fornecido.
        /// </summary>
        /// <param name="date">A data para a qual obter o início do dia.</param>
        /// <param name="tz">O fuso horário usado para determinar o deslocamento UTC.</param>
        /// <returns>A <see cref="DateTimeOffset"/> representando o início da data especificada em UTC.</returns>
        public static DateTimeOffset StartOfDayUtc(DateOnly date, TimeZoneInfo tz)
        {
            var local = date.ToDateTime(TimeOnly.MinValue);
            return new DateTimeOffset(local, tz.GetUtcOffset(local)).ToUniversalTime();
        }
    }
}
