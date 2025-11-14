using RestMini.Application.Common;
using RestMini.Application.Common.Exceptions;
using RestMini.Application.Common.Validation;
using RestMini.Application.Contracts.Orders;
using RestMini.Domain.Abstractions;
using RestMini.Domain.Entities;
using RestMini.Domain.ValueObjects;
using RestMini.Domain.ValueObjects.Filters;

namespace RestMini.Application.Services.Orders;

public sealed class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IClientRepository _clientRepository;

    public OrderService(IOrderRepository orderRepository, IClientRepository clientRepository)
    {
        _orderRepository = orderRepository;
        _clientRepository = clientRepository;
    }

    public async Task<PagedResponse<OrderDto>> SearchAsync(OrderQuery query, CancellationToken cancellationToken)
    {
        DataAnnotationValidator.Validate(query);
        EnsureRange(query.From, query.To);

        var filter = new OrderFilter
        {
            ClientId = query.ClientId,
            Status = query.Status,
            From = query.From,
            To = query.To,
            Page = query.Page,
            PageSize = query.PageSize
        };

        PagedResult<Order> result = await _orderRepository.SearchAsync(filter, cancellationToken);
        var items = result.Items.Select(MapToDto).ToArray();
        return new PagedResponse<OrderDto>(items, result.TotalCount, result.Page, result.PageSize);
    }

    public async Task<OrderDto> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var order = await _orderRepository.GetByIdAsync(id, cancellationToken);
        if (order is null)
        {
            throw new NotFoundException($"Order '{id}' was not found.");
        }

        return MapToDto(order);
    }

    public async Task<Guid> CreateAsync(CreateOrderRequest request, CancellationToken cancellationToken)
    {
        DataAnnotationValidator.Validate(request);
        EnsureClientId(request.ClientId);

        if (await _clientRepository.GetByIdAsync(request.ClientId, cancellationToken) is null)
        {
            throw new NotFoundException($"Client '{request.ClientId}' was not found.");
        }

        var order = new Order
        {
            Id = Guid.NewGuid(),
            ClientId = request.ClientId,
            Amount = request.Amount,
            Currency = request.Currency.ToUpperInvariant(),
            Status = request.Status,
            Description = request.Description,
            CreatedAt = DateTimeOffset.UtcNow
        };

        return await _orderRepository.CreateAsync(order, cancellationToken);
    }

    public async Task UpdateAsync(Guid id, UpdateOrderRequest request, CancellationToken cancellationToken)
    {
        DataAnnotationValidator.Validate(request);
        var existing = await _orderRepository.GetByIdAsync(id, cancellationToken);
        if (existing is null)
        {
            throw new NotFoundException($"Order '{id}' was not found.");
        }

        existing.Amount = request.Amount;
        existing.Currency = request.Currency.ToUpperInvariant();
        existing.Status = request.Status;
        existing.Description = request.Description;
        existing.UpdatedAt = DateTimeOffset.UtcNow;

        await _orderRepository.UpdateAsync(existing, cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var existing = await _orderRepository.GetByIdAsync(id, cancellationToken);
        if (existing is null)
        {
            return;
        }

        await _orderRepository.DeleteAsync(id, cancellationToken);
    }

    private static void EnsureRange(DateTimeOffset? from, DateTimeOffset? to)
    {
        if (from.HasValue && to.HasValue && from.Value > to.Value)
        {
            throw new ValidationException("Invalid date range.", new Dictionary<string, string[]>
            {
                ["from"] = new[] { "From date must be earlier than To date." }
            });
        }
    }

    private static void EnsureClientId(Guid clientId)
    {
        if (clientId == Guid.Empty)
        {
            throw new ValidationException("ClientId is required.", new Dictionary<string, string[]>
            {
                ["clientId"] = new[] { "ClientId cannot be empty." }
            });
        }
    }

    private static OrderDto MapToDto(Order order) => new(
        order.Id,
        order.ClientId,
        order.Amount,
        order.Currency,
        order.Status,
        order.Description,
        order.CreatedAt,
        order.UpdatedAt);
}
