using System;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Paging;

namespace KooliProjekt.Application.Data.Repositories;

public interface IBaseRepository<T> where T : class
{
    Task<PagedResult<T>> ListAsync(int page, int pageSize, CancellationToken cancellationToken,
        Expression<Func<T, bool>> filter = null);
    Task<T> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<T> FindForUpdateAsync(int id, CancellationToken cancellationToken);
    Task<T> AddAsync(T entity, CancellationToken cancellationToken);
    Task UpdateAsync(T entity, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
}
