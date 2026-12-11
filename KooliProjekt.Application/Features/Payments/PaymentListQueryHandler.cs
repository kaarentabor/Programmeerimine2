using KooliProjekt.Application.Infrastructure.Paging;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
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
        var page = await _repository.ListAsync(request.Page, request.PageSize, cancellationToken);
        return new OperationResult<PagedResult<PaymentDto>>(page.Map(PaymentDto.FromEntity));
    }
}
