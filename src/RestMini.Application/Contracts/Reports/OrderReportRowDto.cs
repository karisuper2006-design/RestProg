namespace RestMini.Application.Contracts.Reports;

public sealed record OrderReportRowDto
(
    string Key,
    Guid? ClientId,
    DateTimeOffset? PeriodStart,
    decimal TotalAmount,
    int OrderCount
);
