using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Paging;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories;

public abstract class BaseRepository<T> : IBaseRepository<T> where T : class
{
    private readonly ApplicationDbContext _dbContext;
    private readonly string _keyProperty;

    protected BaseRepository(ApplicationDbContext dbContext, string keyProperty)
    {
        _dbContext = dbContext;
        _keyProperty = keyProperty;
    }

    protected DbSet<T> Entities => _dbContext.Set<T>();

    public virtual Task<PagedResult<T>> ListAsync(int page, int pageSize, CancellationToken cancellationToken,
        Expression<Func<T, bool>> filter = null)
    {
        return ListAsync(Entities, page, pageSize, cancellationToken, filter);
    }

    protected Task<PagedResult<T>> ListAsync(IQueryable<T> query, int page, int pageSize,
        CancellationToken cancellationToken, Expression<Func<T, bool>> filter)
    {
        if (filter != null)
        {
            query = query.Where(filter);
        }

        return query.AsNoTracking()
            .OrderBy(entity => EF.Property<int>(entity, _keyProperty))
            .GetPagedAsync(page, pageSize, cancellationToken);
    }

    public virtual Task<T> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return GetByIdAsync(Entities, id, cancellationToken);
    }

    protected Task<T> GetByIdAsync(IQueryable<T> query, int id, CancellationToken cancellationToken)
    {
        return query.AsNoTracking()
            .FirstOrDefaultAsync(entity => EF.Property<int>(entity, _keyProperty) == id, cancellationToken);
    }

    public async Task<T> FindForUpdateAsync(int id, CancellationToken cancellationToken)
    {
        return await Entities.FindAsync(new object[] { id }, cancellationToken);
    }

    public async Task<T> AddAsync(T entity, CancellationToken cancellationToken)
    {
        await Entities.AddAsync(entity, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public Task UpdateAsync(T entity, CancellationToken cancellationToken)
    {
        var entry = _dbContext.Entry(entity);
        if (entry.State == EntityState.Detached)
        {
            entry.State = EntityState.Modified;
        }

        return _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var entity = await FindForUpdateAsync(id, cancellationToken);
        if (entity == null)
        {
            return false;
        }

        Entities.Remove(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}
