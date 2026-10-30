using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Transactions;

public class TransactionSaveCommand : IRequest<OperationResult<TransactionDto>>, ITransactional
{
    public TransactionDto Transaction { get; set; } = new();
}

public class TransactionDeleteCommand : IRequest<OperationResult>, ITransactional
{
    public int Id { get; set; }
}

public class TransactionSaveCommandHandler : IRequestHandler<TransactionSaveCommand, OperationResult<TransactionDto>>
{
    private readonly ApplicationDbContext _dbContext;

    public TransactionSaveCommandHandler(ApplicationDbContext dbContext) => _dbContext = dbContext;

    public async Task<OperationResult<TransactionDto>> Handle(TransactionSaveCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Transaction;
        var entity = dto.TransactionId == 0
            ? new Transaction()
            : await _dbContext.Transactions.FindAsync(new object[] { dto.TransactionId }, cancellationToken);
        if (entity == null)
            return new OperationResult<TransactionDto>().AddError("Transaction not found.");

        entity.ClientId = dto.ClientId;
        entity.Name = dto.Name;
        entity.StartTime = dto.StartTime;
        entity.EndTime = dto.EndTime;
        entity.TotalPrice = dto.TotalPrice;
        entity.PaidAmount = dto.PaidAmount;
        entity.PaymentMethod = dto.PaymentMethod;
        entity.Summary = dto.Summary;
        if (dto.TransactionId == 0)
            _dbContext.Transactions.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
        dto.TransactionId = entity.TransactionId;
        return new OperationResult<TransactionDto>(dto);
    }
}

public class TransactionDeleteCommandHandler : IRequestHandler<TransactionDeleteCommand, OperationResult>
{
    private readonly ApplicationDbContext _dbContext;

    public TransactionDeleteCommandHandler(ApplicationDbContext dbContext) => _dbContext = dbContext;

    public async Task<OperationResult> Handle(TransactionDeleteCommand request, CancellationToken cancellationToken)
    {
        var entity = await _dbContext.Transactions.FindAsync(new object[] { request.Id }, cancellationToken);
        if (entity == null)
            return new OperationResult().AddError("Transaction not found.");
        _dbContext.Transactions.Remove(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return new OperationResult();
    }
}
