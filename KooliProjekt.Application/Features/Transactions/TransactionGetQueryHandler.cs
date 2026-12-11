using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Transactions;

public class TransactionGetQueryHandler : IRequestHandler<TransactionGetQuery, OperationResult<TransactionDto>>
{
    private readonly ITransactionRepository _repository;

    public TransactionGetQueryHandler(ITransactionRepository repository)
    {
        _repository = repository;
    }

    public async Task<OperationResult<TransactionDto>> Handle(TransactionGetQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        var value = entity == null ? null : TransactionDto.FromEntity(entity);
        return new OperationResult<TransactionDto>(value);
    }
}
