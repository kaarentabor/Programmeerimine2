using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Paging;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories;

public class RegistrationRepository : BaseRepository<Registration>, IRegistrationRepository
{
    public RegistrationRepository(ApplicationDbContext dbContext) : base(dbContext, nameof(Registration.RegistrationId))
    {
    }

    public override Task<Registration> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return GetByIdAsync(WithRelatedData(), id, cancellationToken);
    }

    public override Task<PagedResult<Registration>> ListAsync(int page, int pageSize, CancellationToken cancellationToken,
        Expression<Func<Registration, bool>> filter = null)
    {
        return ListAsync(WithRelatedData(), page, pageSize, cancellationToken, filter);
    }

    private IQueryable<Registration> WithRelatedData()
    {
        return Entities
            .Include(entity => entity.Event)
            .Include(entity => entity.Transaction)
            .ThenInclude(transaction => transaction.Client);
    }
}
