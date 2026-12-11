namespace KooliProjekt.Application.Data.Repositories;

public class ClientRepository : BaseRepository<Client>, IClientRepository
{
    public ClientRepository(ApplicationDbContext dbContext) : base(dbContext, nameof(Client.ClientId))
    {
    }
}
