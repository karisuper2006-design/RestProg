using RestMini.Application.Common;
using RestMini.Application.Contracts.Clients;

namespace RestMini.Application.Services.Clients;

public interface IClientService
{
    Task<PagedResponse<ClientDto>> SearchAsync(ClientQuery query, CancellationToken cancellationToken);
    Task<ClientDto> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<Guid> CreateAsync(CreateClientRequest request, CancellationToken cancellationToken);
    Task UpdateAsync(Guid id, UpdateClientRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
}
