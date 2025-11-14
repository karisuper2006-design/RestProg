using Moq;
using RestMini.Application.Common.Exceptions;
using RestMini.Application.Contracts.Orders;
using RestMini.Application.Services.Orders;
using RestMini.Domain.Abstractions;
using RestMini.Domain.Entities;
using RestMini.Domain.Enums;
using RestMini.Domain.ValueObjects;
using RestMini.Domain.ValueObjects.Filters;

namespace RestMini.Tests.Services;

public sealed class OrderServiceTests
{
    private readonly Mock<IOrderRepository> _orderRepository = new();
    private readonly Mock<IClientRepository> _clientRepository = new();
    private readonly OrderService _service;

    public OrderServiceTests()
    {
        _service = new OrderService(_orderRepository.Object, _clientRepository.Object);
    }

    [Fact]
    public async Task CreateAsync_ThrowsWhenClientMissing()
    {
        var request = new CreateOrderRequest
        {
            ClientId = Guid.NewGuid(),
            Amount = 10,
            Currency = "usd"
        };

        _clientRepository.Setup(r => r.GetByIdAsync(request.ClientId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Client?)null);

        await Assert.ThrowsAsync<NotFoundException>(() => _service.CreateAsync(request, CancellationToken.None));
    }

    [Fact]
    public async Task CreateAsync_PersistsOrderWithUpperCurrency()
    {
        var request = new CreateOrderRequest
        {
            ClientId = Guid.NewGuid(),
            Amount = 125.50m,
            Currency = "eur",
            Status = OrderStatus.Paid
        };

        _clientRepository.Setup(r => r.GetByIdAsync(request.ClientId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Client { Id = request.ClientId, Name = "Client", Email = "client@test" });
        _orderRepository.Setup(r => r.CreateAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Guid.NewGuid());

        await _service.CreateAsync(request, CancellationToken.None);

        _orderRepository.Verify(r => r.CreateAsync(It.Is<Order>(o => o.Currency == "EUR" && o.Status == OrderStatus.Paid), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task SearchAsync_ThrowsOnInvalidRange()
    {
        var query = new OrderQuery
        {
            From = new DateTimeOffset(2024, 5, 10, 0, 0, 0, TimeSpan.Zero),
            To = new DateTimeOffset(2024, 5, 1, 0, 0, 0, TimeSpan.Zero)
        };

        await Assert.ThrowsAsync<ValidationException>(() => _service.SearchAsync(query, CancellationToken.None));
    }

    [Fact]
    public async Task SearchAsync_ReturnsMappedResult()
    {
        var data = new[]
        {
            new Order
            {
                Id = Guid.NewGuid(),
                ClientId = Guid.NewGuid(),
                Amount = 10,
                Currency = "USD",
                Status = OrderStatus.Pending,
                CreatedAt = DateTimeOffset.UtcNow
            }
        };

        _orderRepository.Setup(r => r.SearchAsync(It.IsAny<OrderFilter>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PagedResult<Order>(data, 1, 1, 10));

        var query = new OrderQuery { Page = 1, PageSize = 10 };
        var response = await _service.SearchAsync(query, CancellationToken.None);

        Assert.Single(response.Items);
        Assert.Equal(10, response.Items.First().Amount);
    }
}
