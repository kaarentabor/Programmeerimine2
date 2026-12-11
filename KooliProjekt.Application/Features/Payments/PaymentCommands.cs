using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Payments;

public class PaymentSaveCommand : IRequest<OperationResult<PaymentDto>>, ITransactional
{
    public PaymentDto Payment { get; set; } = new();
}

public class PaymentDeleteCommand : IRequest<OperationResult>, ITransactional
{
    public int Id { get; set; }
}

public class PaymentSaveCommandHandler : IRequestHandler<PaymentSaveCommand, OperationResult<PaymentDto>>
{
    private readonly IPaymentRepository _repository;

    public PaymentSaveCommandHandler(IUnitOfWork unitOfWork) => _repository = unitOfWork.Payments;

    public async Task<OperationResult<PaymentDto>> Handle(PaymentSaveCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Payment;
        var entity = dto.PaymentId == 0
            ? new Payment()
            : await _repository.FindForUpdateAsync(dto.PaymentId, cancellationToken);
        if (entity == null)
            return new OperationResult<PaymentDto>().AddError("Payment not found.");

        entity.RegistrationId = dto.RegistrationId;
        entity.EventId = dto.EventId;
        entity.InvoiceId = dto.InvoiceId;
        entity.Amount = dto.Amount;
        entity.PaymentDate = dto.PaymentDate;
        entity.Status = dto.Status;
        entity.PaymentMethod = dto.PaymentMethod;
        if (dto.PaymentId == 0)
            await _repository.AddAsync(entity, cancellationToken);
        else
            await _repository.UpdateAsync(entity, cancellationToken);
        var saved = await _repository.GetByIdAsync(entity.PaymentId, cancellationToken);
        return new OperationResult<PaymentDto>(PaymentDto.FromEntity(saved));
    }
}

public class PaymentDeleteCommandHandler : IRequestHandler<PaymentDeleteCommand, OperationResult>
{
    private readonly IPaymentRepository _repository;

    public PaymentDeleteCommandHandler(IUnitOfWork unitOfWork) => _repository = unitOfWork.Payments;

    public async Task<OperationResult> Handle(PaymentDeleteCommand request, CancellationToken cancellationToken)
    {
        if (!await _repository.DeleteAsync(request.Id, cancellationToken))
            return new OperationResult().AddError("Payment not found.");
        return new OperationResult();
    }
}
