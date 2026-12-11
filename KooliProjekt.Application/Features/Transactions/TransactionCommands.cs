using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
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
    private readonly ITransactionRepository _repository;

    public TransactionSaveCommandHandler(IUnitOfWork unitOfWork) => _repository = unitOfWork.Transactions;

    public async Task<OperationResult<TransactionDto>> Handle(TransactionSaveCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Transaction;
        var entity = dto.TransactionId == 0
            ? new Transaction()
            : await _repository.FindForUpdateAsync(dto.TransactionId, cancellationToken);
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
            await _repository.AddAsync(entity, cancellationToken);
        else
            await _repository.UpdateAsync(entity, cancellationToken);
        var saved = await _repository.GetByIdAsync(entity.TransactionId, cancellationToken);
        return new OperationResult<TransactionDto>(TransactionDto.FromEntity(saved));
    }
}

public class TransactionDeleteCommandHandler : IRequestHandler<TransactionDeleteCommand, OperationResult>
{
    private readonly ITransactionRepository _repository;

    public TransactionDeleteCommandHandler(IUnitOfWork unitOfWork) => _repository = unitOfWork.Transactions;

    public async Task<OperationResult> Handle(TransactionDeleteCommand request, CancellationToken cancellationToken)
    {
        if (!await _repository.DeleteAsync(request.Id, cancellationToken))
            return new OperationResult().AddError("Transaction not found.");
        return new OperationResult();
    }
}
