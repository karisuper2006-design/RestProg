using RestMini.Domain.Enums;

namespace RestMini.Application.Contracts.Orders;

public sealed record OrderDto
(
    Guid Id,
    Guid ClientId,
    decimal Amount,
    string Currency,
    OrderStatus Status,
    string? Description,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt
);
