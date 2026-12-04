using System.ComponentModel.DataAnnotations;

namespace ProjetoAcademiaAPI.Api.Logging
{
    public sealed class ApiLoggingOptions
    {
        public const string SectionName = "ApiLogging";

        [Range(1, 3_650)]
        public int RetentionDays { get; init; } = 30;

        [Range(1, 1_000_000)]
        public int MaxBodyLength { get; init; } = 4_000;

        public string[] IgnoredPaths { get; init; } = [];

        [MinLength(1)]
        public string[] BodyExcludedPaths { get; init; } = [];
    }

}
