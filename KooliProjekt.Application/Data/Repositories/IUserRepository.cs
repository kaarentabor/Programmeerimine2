using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Data.Repositories;

public interface IUserRepository : IBaseRepository<User>
{
    Task<User> GetByUserNameAsync(string userName, CancellationToken cancellationToken);
    Task<bool> UserNameExistsAsync(string userName, int excludedUserId, CancellationToken cancellationToken);
}
