using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Registrations;

public class RegistrationSaveCommand : IRequest<OperationResult<RegistrationDto>>, ITransactional
{
    public RegistrationDto Registration { get; set; } = new();
}

public class RegistrationDeleteCommand : IRequest<OperationResult>, ITransactional
{
    public int Id { get; set; }
}

public class RegistrationSaveCommandHandler : IRequestHandler<RegistrationSaveCommand, OperationResult<RegistrationDto>>
{
    private readonly ApplicationDbContext _dbContext;

    public RegistrationSaveCommandHandler(ApplicationDbContext dbContext) => _dbContext = dbContext;

    public async Task<OperationResult<RegistrationDto>> Handle(RegistrationSaveCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Registration;
        var entity = dto.RegistrationId == 0
            ? new Registration()
            : await _dbContext.Registrations.FindAsync(new object[] { dto.RegistrationId }, cancellationToken);
        if (entity == null)
            return new OperationResult<RegistrationDto>().AddError("Registration not found.");

        entity.TransactionId = dto.TransactionId;
        entity.EventId = dto.EventId;
        entity.RegistrationTime = dto.RegistrationTime;
        entity.Status = dto.Status;
        if (dto.RegistrationId == 0)
            _dbContext.Registrations.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
        dto.RegistrationId = entity.RegistrationId;
        return new OperationResult<RegistrationDto>(dto);
    }
}

public class RegistrationDeleteCommandHandler : IRequestHandler<RegistrationDeleteCommand, OperationResult>
{
    private readonly ApplicationDbContext _dbContext;

    public RegistrationDeleteCommandHandler(ApplicationDbContext dbContext) => _dbContext = dbContext;

    public async Task<OperationResult> Handle(RegistrationDeleteCommand request, CancellationToken cancellationToken)
    {
        var entity = await _dbContext.Registrations.FindAsync(new object[] { request.Id }, cancellationToken);
        if (entity == null)
            return new OperationResult().AddError("Registration not found.");
        _dbContext.Registrations.Remove(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return new OperationResult();
    }
}
