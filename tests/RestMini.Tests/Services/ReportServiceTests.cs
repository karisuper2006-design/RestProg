using Moq;
using RestMini.Application.Common.Exceptions;
using RestMini.Application.Contracts.Reports;
using RestMini.Application.Services.Reports;
using RestMini.Domain.Abstractions;
using RestMini.Domain.Enums;
using RestMini.Domain.ValueObjects;
using RestMini.Domain.ValueObjects.Filters;

namespace RestMini.Tests.Services;

public sealed class ReportServiceTests
{
    private readonly Mock<IReportRepository> _reportRepository = new();
    private readonly ReportService _service;

    public ReportServiceTests()
    {
        _service = new ReportService(_reportRepository.Object);
    }

    [Fact]
    public async Task GetOrderSummaryAsync_ThrowsOnInvalidRange()
    {
        var request = new OrderReportRequest
        {
            From = new DateTimeOffset(2024, 1, 10, 0, 0, 0, TimeSpan.Zero),
            To = new DateTimeOffset(2024, 1, 1, 0, 0, 0, TimeSpan.Zero)
        };

        await Assert.ThrowsAsync<ValidationException>(() => _service.GetOrderSummaryAsync(request, CancellationToken.None));
    }

    [Fact]
    public async Task GetOrderSummaryAsync_ReturnsMappedRows()
    {
        var rows = new List<OrderReportRow>
        {
            new()
            {
                Key = "2024-05",
                PeriodStart = new DateTimeOffset(2024, 5, 1, 0, 0, 0, TimeSpan.Zero),
                TotalAmount = 500,
                OrderCount = 2
            }
        };

        _reportRepository.Setup(r => r.QueryOrderSummaryAsync(It.IsAny<OrderReportFilter>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(rows);

        var request = new OrderReportRequest { GroupBy = OrderReportGrouping.Month };
        var response = await _service.GetOrderSummaryAsync(request, CancellationToken.None);

        Assert.Single(response);
        Assert.Equal("2024-05", response.First().Key);
        _reportRepository.Verify(r => r.QueryOrderSummaryAsync(It.Is<OrderReportFilter>(f => f.GroupBy == OrderReportGrouping.Month), It.IsAny<CancellationToken>()), Times.Once);
    }
}
