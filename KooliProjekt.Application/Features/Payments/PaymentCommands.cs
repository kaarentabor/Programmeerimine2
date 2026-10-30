using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Data;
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
    private readonly ApplicationDbContext _dbContext;

    public PaymentSaveCommandHandler(ApplicationDbContext dbContext) => _dbContext = dbContext;

    public async Task<OperationResult<PaymentDto>> Handle(PaymentSaveCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Payment;
        var entity = dto.PaymentId == 0
            ? new Payment()
            : await _dbContext.Payments.FindAsync(new object[] { dto.PaymentId }, cancellationToken);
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
            _dbContext.Payments.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
        dto.PaymentId = entity.PaymentId;
        return new OperationResult<PaymentDto>(dto);
    }
}

public class PaymentDeleteCommandHandler : IRequestHandler<PaymentDeleteCommand, OperationResult>
{
    private readonly ApplicationDbContext _dbContext;

    public PaymentDeleteCommandHandler(ApplicationDbContext dbContext) => _dbContext = dbContext;

    public async Task<OperationResult> Handle(PaymentDeleteCommand request, CancellationToken cancellationToken)
    {
        var entity = await _dbContext.Payments.FindAsync(new object[] { request.Id }, cancellationToken);
        if (entity == null)
            return new OperationResult().AddError("Payment not found.");
        _dbContext.Payments.Remove(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return new OperationResult();
    }
}
