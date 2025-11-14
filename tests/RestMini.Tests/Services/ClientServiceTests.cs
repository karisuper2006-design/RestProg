using Moq;
using RestMini.Application.Common.Exceptions;
using RestMini.Application.Contracts.Clients;
using RestMini.Application.Services.Clients;
using RestMini.Domain.Abstractions;
using RestMini.Domain.Entities;
using RestMini.Domain.ValueObjects;
using RestMini.Domain.ValueObjects.Filters;

namespace RestMini.Tests.Services;

public sealed class ClientServiceTests
{
    private readonly Mock<IClientRepository> _clientRepository = new();
    private readonly ClientService _service;

    public ClientServiceTests()
    {
        _service = new ClientService(_clientRepository.Object);
    }

    [Fact]
    public async Task CreateAsync_NormalizesEmailAndPersists()
    {
        _clientRepository.Setup(r => r.EmailExistsAsync(It.IsAny<string>(), null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _clientRepository.Setup(r => r.CreateAsync(It.IsAny<Client>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Guid.NewGuid());

        var request = new CreateClientRequest
        {
            Name = "Acme",
            Email = "ADMIN@ACME.IO",
            Phone = "+1-555",
            Notes = "new"
        };

        await _service.CreateAsync(request, CancellationToken.None);

        _clientRepository.Verify(r => r.CreateAsync(It.Is<Client>(c => c.Email == "admin@acme.io"), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_ThrowsConflictWhenEmailExists()
    {
        _clientRepository.Setup(r => r.EmailExistsAsync(It.IsAny<string>(), null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var request = new CreateClientRequest { Name = "Acme", Email = "duplicate@test" };

        await Assert.ThrowsAsync<ConflictException>(() => _service.CreateAsync(request, CancellationToken.None));
    }

    [Fact]
    public async Task DeleteAsync_ThrowsWhenClientHasOrders()
    {
        var clientId = Guid.NewGuid();
        _clientRepository.Setup(r => r.GetByIdAsync(clientId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Client { Id = clientId, Name = "Test", Email = "test@test" });
        _clientRepository.Setup(r => r.HasOrdersAsync(clientId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        await Assert.ThrowsAsync<ConflictException>(() => _service.DeleteAsync(clientId, CancellationToken.None));
    }

    [Fact]
    public async Task SearchAsync_ReturnsPagedDto()
    {
        var filter = new ClientFilter { Page = 1, PageSize = 2 };
        var paged = new PagedResult<Client>(new[]
        {
            new Client { Id = Guid.NewGuid(), Name = "Alice", Email = "alice@test", CreatedAt = DateTimeOffset.UtcNow },
            new Client { Id = Guid.NewGuid(), Name = "Bob", Email = "bob@test", CreatedAt = DateTimeOffset.UtcNow }
        }, 2, 1, 2);

        _clientRepository.Setup(r => r.SearchAsync(It.IsAny<ClientFilter>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(paged);

        var query = new ClientQuery { Page = 1, PageSize = 2 };
        var response = await _service.SearchAsync(query, CancellationToken.None);

        Assert.Equal(2, response.Items.Count);
        Assert.Equal(2, response.TotalCount);
        _clientRepository.Verify(r => r.SearchAsync(It.Is<ClientFilter>(f => f.Page == 1), It.IsAny<CancellationToken>()), Times.Once);
    }
}
