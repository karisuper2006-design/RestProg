using Microsoft.AspNetCore.Mvc;
using RestMini.Application.Contracts.Reports;
using RestMini.Application.Services.Reports;

namespace RestMini.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;

    public ReportsController(IReportService reportService)
    {
        _reportService = reportService;
    }

    [HttpGet("orders/summary")]
    [ProducesResponseType(typeof(IReadOnlyCollection<OrderReportRowDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyCollection<OrderReportRowDto>>> GetOrderSummary([FromQuery] OrderReportRequest request, CancellationToken cancellationToken)
    {
        var rows = await _reportService.GetOrderSummaryAsync(request, cancellationToken);
        return Ok(rows);
    }
}
