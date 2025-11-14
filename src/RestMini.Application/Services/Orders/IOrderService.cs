using RestMini.Application.Common;
using RestMini.Application.Contracts.Orders;

namespace RestMini.Application.Services.Orders;

public interface IOrderService
{
    Task<PagedResponse<OrderDto>> SearchAsync(OrderQuery query, CancellationToken cancellationToken);
    Task<OrderDto> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<Guid> CreateAsync(CreateOrderRequest request, CancellationToken cancellationToken);
    Task UpdateAsync(Guid id, UpdateOrderRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
}
