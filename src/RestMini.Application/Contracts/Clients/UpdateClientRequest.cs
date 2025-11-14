using System.ComponentModel.DataAnnotations;

namespace RestMini.Application.Contracts.Clients;

public sealed class UpdateClientRequest
{
    [Required]
    [StringLength(150)]
    public string Name { get; init; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(200)]
    public string Email { get; init; } = string.Empty;

    [Phone]
    [StringLength(30)]
    public string? Phone { get; init; }

    [StringLength(500)]
    public string? Notes { get; init; }

    public bool IsActive { get; init; } = true;
}
