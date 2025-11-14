using System;
using System.Threading;
using System.Threading.Tasks;
using RestMini.Domain.Entities;
using RestMini.Domain.ValueObjects;
using RestMini.Domain.ValueObjects.Filters;

namespace RestMini.Domain.Abstractions;

public interface IOrderRepository
{
    Task<PagedResult<Order>> SearchAsync(OrderFilter filter, CancellationToken cancellationToken);
    Task<Order?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<Guid> CreateAsync(Order order, CancellationToken cancellationToken);
    Task UpdateAsync(Order order, CancellationToken cancellationToken);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
}
