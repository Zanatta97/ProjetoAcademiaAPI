using FluentAssertions;
using FluentValidation.Results;

namespace ProjetoAcademiaAPI.UnitTests.Helpers
{
    internal static class ValidationAssertions
    {
        /// <summary>
        /// Confere que todos os erros são da propriedade informada, com a mensagem esperada.
        /// </summary>
        public static void ShouldOnlyFailWith(this ValidationResult result, string propertyName, string message)
        {
            result.Errors.Select(e => (e.PropertyName, e.ErrorMessage)).Distinct()
                .Should().Equal((propertyName, message));
        }

        /// <summary>Troca o marcador do FluentValidation pelo limite, como acontece na resposta real.</summary>
        public static string WithMaxLength(this string message, int maxLength) =>
            message.Replace("{MaxLength}", maxLength.ToString());
    }
}
