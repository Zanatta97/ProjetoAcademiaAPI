using FluentAssertions;
using ProjetoAcademiaAPI.Domain.Enums;

namespace ProjetoAcademiaAPI.UnitTests.Domain
{
    public sealed class WeightTypeTests
    {
        [Fact]
        public void ConvertToKg_ShouldRoundPoundsToTwoDecimals()
        {
            WeightType.Lb.ConvertToKg(0).Should().Be(0m);
            WeightType.Lb.ConvertToKg(45).Should().Be(20.41m);  // 20,41165665
            WeightType.Lb.ConvertToKg(100).Should().Be(45.36m); // 45,359237
            // Exatamente 226796,185: a metade vai para longe do zero, e não para o par (,18).
            WeightType.Lb.ConvertToKg(500_000).Should().Be(226_796.19m);
        }

        [Fact]
        public void ConvertToKg_ShouldKeepKgAndIgnorePlate()
        {
            WeightType.Kg.ConvertToKg(62.5m).Should().Be(62.5m);
            WeightType.Plate.ConvertToKg(10).Should().BeNull();
        }

        [Fact]
        public void ToVolumeKg_ShouldEstimateOnlyPlates()
        {
            WeightType.Kg.ToVolumeKg(62.5m).Should().Be(62.5m);
            WeightType.Lb.ToVolumeKg(45).Should().Be(20.41m);
            WeightType.Plate.ToVolumeKg(10).Should().Be(50);
        }

        [Fact]
        public void Conversions_ShouldThrow_WhenWeightTypeIsUnknown()
        {
            var convert = () => ((WeightType)99).ConvertToKg(1);
            var volume = () => ((WeightType)99).ToVolumeKg(1);

            convert.Should().Throw<ArgumentOutOfRangeException>();
            volume.Should().Throw<ArgumentOutOfRangeException>();
        }
    }
}
