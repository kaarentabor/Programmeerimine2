using KooliProjekt.Application.Infrastructure.Paging;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Transactions;

public class TransactionListQueryHandler : IRequestHandler<TransactionListQuery, OperationResult<PagedResult<TransactionDto>>>
{
    private readonly ITransactionRepository _repository;

    public TransactionListQueryHandler(ITransactionRepository repository)
    {
        _repository = repository;
    }

    public async Task<OperationResult<PagedResult<TransactionDto>>> Handle(TransactionListQuery request, CancellationToken cancellationToken)
    {
        var page = await _repository.ListAsync(request.Page, request.PageSize, cancellationToken);
        return new OperationResult<PagedResult<TransactionDto>>(page.Map(TransactionDto.FromEntity));
    }
}
