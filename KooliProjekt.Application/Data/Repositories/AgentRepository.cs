namespace KooliProjekt.Application.Data.Repositories;

public class AgentRepository : BaseRepository<Agent>, IAgentRepository
{
    public AgentRepository(ApplicationDbContext dbContext) : base(dbContext, nameof(Agent.AgentId))
    {
    }
}
