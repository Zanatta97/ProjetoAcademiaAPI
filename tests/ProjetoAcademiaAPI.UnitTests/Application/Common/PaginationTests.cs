using FluentAssertions;
using ProjetoAcademiaAPI.Application.Common;

namespace ProjetoAcademiaAPI.UnitTests.Application.Common
{
    public sealed class PaginationTests
    {
        [Fact]
        public void PaginationParameters_ShouldHaveDefaults()
        {
            var paging = new PaginationParameters();

            (paging.Page, paging.PageSize).Should().Be((1, 20));
        }

        [Theory]
        [InlineData(-5, 1)]
        [InlineData(0, 1)]
        [InlineData(3, 3)]
        public void Page_ShouldHaveMinimumOfOne(int value, int expected)
        {
            new PaginationParameters { Page = value }.Page.Should().Be(expected);
        }

        [Theory]
        [InlineData(-5, 1)]
        [InlineData(0, 1)]
        [InlineData(100, 100)]
        [InlineData(101, 100)]
        public void PageSize_ShouldBeClamped(int value, int expected)
        {
            new PaginationParameters { PageSize = value }.PageSize.Should().Be(expected);
        }

        [Fact]
        public void Page_ShouldNotOverflowSkip_WhenPageIsHuge()
        {
            var paging = new PaginationParameters { Page = int.MaxValue, PageSize = int.MaxValue };

            var skip = () => checked((paging.Page - 1) * paging.PageSize);

            skip.Should().NotThrow();
        }

        [Theory]
        [InlineData(1, 0, 0, false, false)]
        [InlineData(1, 10, 1, false, false)]
        [InlineData(1, 11, 2, false, true)]
        [InlineData(2, 25, 3, true, true)]
        [InlineData(3, 25, 3, true, false)]
        public void PagedResponse_ShouldCalculateNavigation(
            int page, int totalCount, int totalPages, bool hasPrevious, bool hasNext)
        {
            var response = new PagedResponse<int>([], page, PageSize: 10, totalCount);

            response.TotalPages.Should().Be(totalPages);
            response.HasPreviousPage.Should().Be(hasPrevious);
            response.HasNextPage.Should().Be(hasNext);
        }

        [Fact]
        public void Map_ShouldConvertItemsAndKeepTotals()
        {
            var response = new PagedResponse<int>([1, 2], 2, 2, 7).Map(i => $"n{i}");

            response.Items.Should().Equal("n1", "n2");
            (response.Page, response.PageSize, response.TotalCount).Should().Be((2, 2, 7));
        }
    }
}
