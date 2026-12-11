using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories;

public class UserRepository : BaseRepository<User>, IUserRepository
{
    public UserRepository(ApplicationDbContext dbContext) : base(dbContext, nameof(User.Id))
    {
    }

    public Task<User> GetByUserNameAsync(string userName, CancellationToken cancellationToken)
    {
        return Entities.AsNoTracking()
            .FirstOrDefaultAsync(user => user.UserName == userName, cancellationToken);
    }

    public Task<bool> UserNameExistsAsync(string userName, int excludedUserId, CancellationToken cancellationToken)
    {
        return Entities.AnyAsync(user => user.UserName == userName && user.Id != excludedUserId, cancellationToken);
    }
}
