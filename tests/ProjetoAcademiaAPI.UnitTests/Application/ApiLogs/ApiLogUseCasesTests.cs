using FluentAssertions;
using FluentValidation;
using NSubstitute;
using ProjetoAcademiaAPI.Application.Common;
using ProjetoAcademiaAPI.Application.Features.ApiLogs.Requests;
using ProjetoAcademiaAPI.Application.Features.ApiLogs.UseCases;
using ProjetoAcademiaAPI.Application.Features.ApiLogs.Validators;
using ProjetoAcademiaAPI.Application.Interfaces;
using ProjetoAcademiaAPI.Application.Interfaces.Repositories;
using ProjetoAcademiaAPI.Domain.Common;
using ProjetoAcademiaAPI.Domain.Entities;
using ProjetoAcademiaAPI.Domain.Exceptions;

namespace ProjetoAcademiaAPI.UnitTests.Application.ApiLogs
{
    public sealed class ApiLogUseCasesTests
    {
        private readonly IApiLogRepository _repository = Substitute.For<IApiLogRepository>();
        private readonly IApiLogSwitch _logSwitch = Substitute.For<IApiLogSwitch>();

        [Fact]
        public async Task GetById_ShouldThrowNotFound_WhenLogDoesNotExist()
        {
            var act = () => new GetApiLogByIdUseCase(_repository).ExecuteAsync(1, CancellationToken.None);

            await act.Should().ThrowAsync<NotFoundException>().WithMessage(Messages.ApiLogNotFound);
        }

        [Fact]
        public async Task List_ShouldForwardFiltersAndMapPage()
        {
            var from = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);
            var to = from.AddDays(1);
            var paging = new PaginationParameters { Page = 2, PageSize = 5 };
            var log = ApiLog.Create("t", from, "GET", "/api/workouts", null, 404, 3, "u", "corpo", "resposta", null);
            _repository.ListAsync(from, to, "u", "/api", 404, true, paging, Arg.Any<CancellationToken>())
                .Returns(new PagedResponse<ApiLog>([log], 2, 5, 6));
            var useCase = new ListApiLogUseCase(_repository, new ListApiLogsRequestValidator());

            var page = await useCase.ExecuteAsync(new(from, to, "u", "/api", 404, true), paging, CancellationToken.None);

            page.TotalCount.Should().Be(6);
            page.Items.Should().ContainSingle().Which.Should().BeEquivalentTo(
                new { TraceId = "t", Path = "/api/workouts", StatusCode = 404, UserId = "u", IsError = true });
        }

        [Fact]
        public async Task List_ShouldNotQuery_WhenRequestIsInvalid()
        {
            var useCase = new ListApiLogUseCase(_repository, new ListApiLogsRequestValidator());

            var act = () => useCase.ExecuteAsync(new(null, null, null, null, 42), new(), CancellationToken.None);

            await act.Should().ThrowAsync<ValidationException>();
            _repository.ReceivedCalls().Should().BeEmpty();
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void UpdateSettings_ShouldSetSwitchAndReturnCurrentState(bool enabled)
        {
            _logSwitch.When(s => s.Set(enabled)).Do(_ => _logSwitch.IsEnabled.Returns(enabled));

            var response = new UpdateApiLogSettingsUseCase(_logSwitch).Execute(new UpdateApiLogSettingsRequest(enabled));

            _logSwitch.Received(1).Set(enabled);
            response.DetailedLoggingEnabled.Should().Be(enabled);
        }
    }
}
