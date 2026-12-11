using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Paging;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories;

public class EventRepository : BaseRepository<Event>, IEventRepository
{
    public EventRepository(ApplicationDbContext dbContext) : base(dbContext, nameof(Event.EventId))
    {
    }

    public override Task<Event> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return GetByIdAsync(WithRelatedData(), id, cancellationToken);
    }

    public override Task<PagedResult<Event>> ListAsync(int page, int pageSize, CancellationToken cancellationToken,
        Expression<Func<Event, bool>> filter = null)
    {
        return ListAsync(WithRelatedData(), page, pageSize, cancellationToken, filter);
    }

    private IQueryable<Event> WithRelatedData()
    {
        return Entities
            .Include(entity => entity.Client);
    }
}
