using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Paging;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories;

public class TransactionRepository : BaseRepository<Transaction>, ITransactionRepository
{
    public TransactionRepository(ApplicationDbContext dbContext) : base(dbContext, nameof(Transaction.TransactionId))
    {
    }

    public override Task<Transaction> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return GetByIdAsync(WithRelatedData(), id, cancellationToken);
    }

    public override Task<PagedResult<Transaction>> ListAsync(int page, int pageSize, CancellationToken cancellationToken,
        Expression<Func<Transaction, bool>> filter = null)
    {
        return ListAsync(WithRelatedData(), page, pageSize, cancellationToken, filter);
    }

    private IQueryable<Transaction> WithRelatedData()
    {
        return Entities
            .Include(entity => entity.Client);
    }
}
