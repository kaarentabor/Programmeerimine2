#nullable enable annotations
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Features.Clients;

public class ClientDto
{
    public int ClientId { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string? Phone { get; set; }

    internal static ClientDto FromEntity(Client entity) => new()
    {
        ClientId = entity.ClientId,
        Name = entity.Name,
        Email = entity.Email,
        Phone = entity.Phone
    };
}
