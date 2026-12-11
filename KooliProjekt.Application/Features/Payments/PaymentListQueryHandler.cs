using System;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Payments;

public class PaymentListQueryHandler : IRequestHandler<PaymentListQuery, OperationResult<PagedResult<PaymentDto>>>
{
    private readonly IPaymentRepository _repository;

    public PaymentListQueryHandler(IPaymentRepository repository)
    {
        _repository = repository;
    }

    public async Task<OperationResult<PagedResult<PaymentDto>>> Handle(PaymentListQuery request, CancellationToken cancellationToken)
    {
        var minimum = AmountRange.InclusiveMinimum(request.AmountMin);
        var maximum = AmountRange.InclusiveMaximum(request.AmountMax);

        if (request.EventId <= 0 ||
            request.RegistrationId <= 0 ||
            AmountRange.IsEmpty(minimum, maximum) ||
            request.PaymentDateFrom > request.PaymentDateTo)
        {
            return new OperationResult<PagedResult<PaymentDto>>(
                PagedResult<PaymentDto>.Empty(request.PageSize, request.Page));
        }

        var status = request.Status?.Trim();
        var paymentMethod = request.PaymentMethod?.Trim();
        var from = request.PaymentDateFrom?.ToDateTime(TimeOnly.MinValue);
        var toExclusive = DateRange.EndExclusive(request.PaymentDateTo);

        var page = await _repository.ListAsync(request.Page, request.PageSize, cancellationToken,
            entity => (request.EventId == null || entity.EventId == request.EventId) &&
                (request.RegistrationId == null || entity.RegistrationId == request.RegistrationId) &&
                (string.IsNullOrEmpty(status) || entity.Status == status) &&
                (string.IsNullOrEmpty(paymentMethod) || entity.PaymentMethod == paymentMethod) &&
                (minimum == null || entity.Amount >= minimum) &&
                (maximum == null || entity.Amount <= maximum) &&
                (from == null || entity.PaymentDate >= from) &&
                (toExclusive == null || entity.PaymentDate < toExclusive));

        return new OperationResult<PagedResult<PaymentDto>>(page.Map(PaymentDto.FromEntity));
    }
}
