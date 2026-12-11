using System;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Paging;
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
        var minimum = AmountRange.InclusiveMinimum(request.TotalPriceMin);
        var maximum = AmountRange.InclusiveMaximum(request.TotalPriceMax);

        if (request.ClientId <= 0 ||
            request.StartTimeFrom > request.StartTimeTo ||
            AmountRange.IsEmpty(minimum, maximum))
        {
            return new OperationResult<PagedResult<TransactionDto>>(
                PagedResult<TransactionDto>.Empty(request.PageSize, request.Page));
        }

        var name = request.Name?.Trim();
        var paymentMethod = request.PaymentMethod?.Trim();
        var from = request.StartTimeFrom?.ToDateTime(TimeOnly.MinValue);
        var toExclusive = DateRange.EndExclusive(request.StartTimeTo);

        var page = await _repository.ListAsync(request.Page, request.PageSize, cancellationToken,
            entity => (string.IsNullOrEmpty(name) || entity.Name.Contains(name)) &&
                (request.ClientId == null || entity.ClientId == request.ClientId) &&
                (string.IsNullOrEmpty(paymentMethod) || entity.PaymentMethod == paymentMethod) &&
                (from == null || entity.StartTime >= from) &&
                (toExclusive == null || entity.StartTime < toExclusive) &&
                (minimum == null || entity.TotalPrice >= minimum) &&
                (maximum == null || entity.TotalPrice <= maximum) &&
                (request.HasOutstandingAmount == null ||
                    request.HasOutstandingAmount == (entity.TotalPrice > entity.PaidAmount)));

        return new OperationResult<PagedResult<TransactionDto>>(page.Map(TransactionDto.FromEntity));
    }
}
