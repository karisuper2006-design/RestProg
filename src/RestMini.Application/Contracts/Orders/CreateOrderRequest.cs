using System.ComponentModel.DataAnnotations;
using RestMini.Domain.Enums;

namespace RestMini.Application.Contracts.Orders;

public sealed class CreateOrderRequest
{
    [Required]
    public Guid ClientId { get; init; }

    [Range(0.01, 1000000)]
    public decimal Amount { get; init; }

    [Required]
    [StringLength(3, MinimumLength = 3)]
    public string Currency { get; init; } = "USD";

    public OrderStatus Status { get; init; } = OrderStatus.Pending;

    [StringLength(500)]
    public string? Description { get; init; }
}
