using RestMini.Application.Common;
using RestMini.Application.Common.Exceptions;
using RestMini.Application.Common.Validation;
using RestMini.Application.Contracts.Clients;
using RestMini.Domain.Abstractions;
using RestMini.Domain.Entities;
using RestMini.Domain.ValueObjects;
using RestMini.Domain.ValueObjects.Filters;

namespace RestMini.Application.Services.Clients;

public sealed class ClientService : IClientService
{
    private readonly IClientRepository _clientRepository;

    public ClientService(IClientRepository clientRepository)
    {
        _clientRepository = clientRepository;
    }

    public async Task<PagedResponse<ClientDto>> SearchAsync(ClientQuery query, CancellationToken cancellationToken)
    {
        DataAnnotationValidator.Validate(query);
        var filter = new ClientFilter
        {
            Search = query.Search,
            IsActive = query.IsActive,
            Page = query.Page,
            PageSize = query.PageSize,
            SortBy = query.SortBy,
            SortDescending = query.Desc
        };

        PagedResult<Client> result = await _clientRepository.SearchAsync(filter, cancellationToken);
        var items = result.Items.Select(MapToDto).ToArray();
        return new PagedResponse<ClientDto>(items, result.TotalCount, result.Page, result.PageSize);
    }

    public async Task<ClientDto> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var client = await _clientRepository.GetByIdAsync(id, cancellationToken);
        if (client is null)
        {
            throw new NotFoundException($"Client '{id}' was not found.");
        }

        return MapToDto(client);
    }

    public async Task<Guid> CreateAsync(CreateClientRequest request, CancellationToken cancellationToken)
    {
        DataAnnotationValidator.Validate(request);
        await EnsureEmailUniqueAsync(request.Email, null, cancellationToken);

        var client = new Client
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim(),
            Email = request.Email.Trim().ToLowerInvariant(),
            Phone = request.Phone?.Trim(),
            Notes = request.Notes,
            CreatedAt = DateTimeOffset.UtcNow,
            IsActive = true
        };

        return await _clientRepository.CreateAsync(client, cancellationToken);
    }

    public async Task UpdateAsync(Guid id, UpdateClientRequest request, CancellationToken cancellationToken)
    {
        DataAnnotationValidator.Validate(request);
        var existing = await _clientRepository.GetByIdAsync(id, cancellationToken);
        if (existing is null)
        {
            throw new NotFoundException($"Client '{id}' was not found.");
        }

        await EnsureEmailUniqueAsync(request.Email, id, cancellationToken);

        existing.Name = request.Name.Trim();
        existing.Email = request.Email.Trim().ToLowerInvariant();
        existing.Phone = request.Phone?.Trim();
        existing.Notes = request.Notes;
        existing.IsActive = request.IsActive;
        existing.UpdatedAt = DateTimeOffset.UtcNow;

        await _clientRepository.UpdateAsync(existing, cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var existing = await _clientRepository.GetByIdAsync(id, cancellationToken);
        if (existing is null)
        {
            return;
        }

        if (await _clientRepository.HasOrdersAsync(id, cancellationToken))
        {
            throw new ConflictException("Client has related orders and cannot be deleted.");
        }

        await _clientRepository.DeleteAsync(id, cancellationToken);
    }

    private async Task EnsureEmailUniqueAsync(string email, Guid? excludingId, CancellationToken cancellationToken)
    {
        var normalized = email.Trim().ToLowerInvariant();
        var exists = await _clientRepository.EmailExistsAsync(normalized, excludingId, cancellationToken);
        if (exists)
        {
            throw new ConflictException("Client with the same email already exists.");
        }
    }

    private static ClientDto MapToDto(Client client) => new(
        client.Id,
        client.Name,
        client.Email,
        client.Phone,
        client.Notes,
        client.IsActive,
        client.CreatedAt,
        client.UpdatedAt);
}
