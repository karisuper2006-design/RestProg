namespace RestMini.Application.Contracts.Clients;

public sealed record ClientDto
(
    Guid Id,
    string Name,
    string Email,
    string? Phone,
    string? Notes,
    bool IsActive,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt
);
