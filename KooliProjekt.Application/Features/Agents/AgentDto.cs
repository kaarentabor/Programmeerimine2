using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Features.Agents;

public class AgentDto
{
    public int AgentId { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string Role { get; set; }

    internal static AgentDto FromEntity(Agent entity) => new()
    {
        AgentId = entity.AgentId,
        Name = entity.Name,
        Email = entity.Email,
        Role = entity.Role
    };
}
