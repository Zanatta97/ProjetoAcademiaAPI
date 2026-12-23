using FluentAssertions;
using ProjetoAcademiaAPI.Domain.Entities;

namespace ProjetoAcademiaAPI.UnitTests.Domain
{
    public sealed class ApiLogTests
    {
        private static ApiLog Create(
            int statusCode = 200,
            Exception? exception = null,
            string traceId = "trace",
            string method = "GET",
            string path = "/api/workouts",
            string? queryString = null) =>
            ApiLog.Create(traceId, DateTimeOffset.UnixEpoch, method, path, queryString, statusCode, 5, null, null, null, exception);

        [Theory]
        [InlineData(200, false)]
        [InlineData(399, false)]
        [InlineData(400, true)]
        [InlineData(500, true)]
        public void Create_ShouldFlagError_BasedOnStatusCode(int statusCode, bool expected)
        {
            Create(statusCode).IsError.Should().Be(expected);
        }

        [Fact]
        public void Create_ShouldFlagErrorAndKeepMessage_WhenThereIsException()
        {
            var log = Create(200, new InvalidOperationException("falhou"));

            log.IsError.Should().BeTrue();
            log.ExceptionMessage.Should().Be("falhou");
        }

        [Fact]
        public void Create_ShouldTruncateFieldsToColumnSize()
        {
            var huge = new string('x', 5_000);

            var log = Create(traceId: huge, method: huge, path: huge);

            log.TraceId.Should().HaveLength(ApiLog.MaxTraceIdLength);
            log.Method.Should().HaveLength(ApiLog.MaxMethodLength);
            log.Path.Should().HaveLength(ApiLog.MaxUrlLength);
        }

        // A coluna query_string também tem MaxUrlLength.
        [Fact]
        public void Create_ShouldTruncateQueryStringToColumnSize()
        {
            var log = Create(queryString: "?" + new string('x', 5_000));

            log.QueryString.Should().HaveLength(ApiLog.MaxUrlLength);
        }

        [Fact]
        public void Create_ShouldKeepQueryStringNull_WhenItIsNotCaptured()
        {
            Create(queryString: null).QueryString.Should().BeNull();
        }
    }
}
