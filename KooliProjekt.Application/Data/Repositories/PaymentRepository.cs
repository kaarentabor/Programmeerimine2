using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Paging;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories;

public class PaymentRepository : BaseRepository<Payment>, IPaymentRepository
{
    public PaymentRepository(ApplicationDbContext dbContext) : base(dbContext, nameof(Payment.PaymentId))
    {
    }

    public override Task<Payment> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return GetByIdAsync(WithRelatedData(), id, cancellationToken);
    }

    public override Task<PagedResult<Payment>> ListAsync(int page, int pageSize, CancellationToken cancellationToken,
        Expression<Func<Payment, bool>> filter = null)
    {
        return ListAsync(WithRelatedData(), page, pageSize, cancellationToken, filter);
    }

    private IQueryable<Payment> WithRelatedData()
    {
        return Entities
            .Include(entity => entity.Event)
            .Include(entity => entity.Registration)
            .ThenInclude(registration => registration.Transaction)
            .ThenInclude(transaction => transaction.Client);
    }
}
