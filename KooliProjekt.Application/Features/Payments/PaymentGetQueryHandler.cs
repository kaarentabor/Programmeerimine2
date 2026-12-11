using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Payments;

public class PaymentGetQueryHandler : IRequestHandler<PaymentGetQuery, OperationResult<PaymentDto>>
{
    private readonly IPaymentRepository _repository;

    public PaymentGetQueryHandler(IPaymentRepository repository)
    {
        _repository = repository;
    }

    public async Task<OperationResult<PaymentDto>> Handle(PaymentGetQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        var value = entity == null ? null : PaymentDto.FromEntity(entity);
        return new OperationResult<PaymentDto>(value);
    }
}
