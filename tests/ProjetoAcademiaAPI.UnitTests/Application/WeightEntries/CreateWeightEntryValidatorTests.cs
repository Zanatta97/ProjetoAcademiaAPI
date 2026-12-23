using FluentAssertions;
using ProjetoAcademiaAPI.Application.Features.WeightEntries.Requests;
using ProjetoAcademiaAPI.Application.Features.WeightEntries.Validators;
using ProjetoAcademiaAPI.Domain.Common;
using ProjetoAcademiaAPI.UnitTests.Helpers;

namespace ProjetoAcademiaAPI.UnitTests.Application.WeightEntries
{
    public sealed class CreateWeightEntryValidatorTests
    {
        private static readonly WeightEntryRequest Valid = new(new DateOnly(2026, 1, 5), 80m);

        private readonly CreateWeightEntryValidator _validator = new();

        [Theory]
        [InlineData(0.1)]
        [InlineData(500)]
        public void Validate_ShouldAcceptWeightWithinRange(double weight)
        {
            _validator.Validate(Valid with { Weight = (decimal)weight }).IsValid.Should().BeTrue();
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(500.01)]
        public void Validate_ShouldReject_WhenWeightIsOutOfRange(double weight)
        {
            _validator.Validate(Valid with { Weight = (decimal)weight })
                .ShouldOnlyFailWith("Weight", Messages.ValidationWeightEntryWeightInvalid);
        }

        [Fact]
        public void Validate_ShouldReject_WhenDateIsMissing()
        {
            _validator.Validate(Valid with { EntryDate = default })
                .ShouldOnlyFailWith("EntryDate", Messages.ValidationWeightEntryDateEmpty);
        }

        [Fact]
        public void Validate_ShouldReject_WhenDateIsInTheFuture()
        {
            // Folga de 3 dias: a regra tolera um dia por causa do fuso, e o teste não pode depender da hora.
            var future = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(3);

            _validator.Validate(Valid with { EntryDate = future })
                .ShouldOnlyFailWith("EntryDate", Messages.ValidationWeightEntryDateFuture);
        }
    }
}
