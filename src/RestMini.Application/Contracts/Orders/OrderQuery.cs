using System.ComponentModel.DataAnnotations;
using RestMini.Domain.Enums;

namespace RestMini.Application.Contracts.Orders;

public sealed class OrderQuery
{
    public Guid? ClientId { get; init; }

    public OrderStatus? Status { get; init; }

    public DateTimeOffset? From { get; init; }

    public DateTimeOffset? To { get; init; }

    [Range(1, 1000)]
    public int Page { get; init; } = 1;

    [Range(1, 200)]
    public int PageSize { get; init; } = 20;
}
