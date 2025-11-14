using Microsoft.AspNetCore.Mvc;
using RestMini.Application.Common;
using RestMini.Application.Contracts.Clients;
using RestMini.Application.Services.Clients;

namespace RestMini.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ClientsController : ControllerBase
{
    private readonly IClientService _clientService;

    public ClientsController(IClientService clientService)
    {
        _clientService = clientService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResponse<ClientDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResponse<ClientDto>>> GetClients([FromQuery] ClientQuery query, CancellationToken cancellationToken)
    {
        var result = await _clientService.SearchAsync(query, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ClientDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<ClientDto>> GetClient(Guid id, CancellationToken cancellationToken)
    {
        var client = await _clientService.GetByIdAsync(id, cancellationToken);
        return Ok(client);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult> CreateClient([FromBody] CreateClientRequest request, CancellationToken cancellationToken)
    {
        var id = await _clientService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetClient), new { id }, null);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> UpdateClient(Guid id, [FromBody] UpdateClientRequest request, CancellationToken cancellationToken)
    {
        await _clientService.UpdateAsync(id, request, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteClient(Guid id, CancellationToken cancellationToken)
    {
        await _clientService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
