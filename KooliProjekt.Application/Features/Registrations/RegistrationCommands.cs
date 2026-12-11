using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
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
    private readonly IRegistrationRepository _repository;

    public RegistrationSaveCommandHandler(IUnitOfWork unitOfWork) => _repository = unitOfWork.Registrations;

    public async Task<OperationResult<RegistrationDto>> Handle(RegistrationSaveCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Registration;
        var entity = dto.RegistrationId == 0
            ? new Registration()
            : await _repository.FindForUpdateAsync(dto.RegistrationId, cancellationToken);
        if (entity == null)
            return new OperationResult<RegistrationDto>().AddError("Registration not found.");

        entity.TransactionId = dto.TransactionId;
        entity.EventId = dto.EventId;
        entity.RegistrationTime = dto.RegistrationTime;
        entity.Status = dto.Status;
        if (dto.RegistrationId == 0)
            await _repository.AddAsync(entity, cancellationToken);
        else
            await _repository.UpdateAsync(entity, cancellationToken);
        var saved = await _repository.GetByIdAsync(entity.RegistrationId, cancellationToken);
        return new OperationResult<RegistrationDto>(RegistrationDto.FromEntity(saved));
    }
}

public class RegistrationDeleteCommandHandler : IRequestHandler<RegistrationDeleteCommand, OperationResult>
{
    private readonly IRegistrationRepository _repository;

    public RegistrationDeleteCommandHandler(IUnitOfWork unitOfWork) => _repository = unitOfWork.Registrations;

    public async Task<OperationResult> Handle(RegistrationDeleteCommand request, CancellationToken cancellationToken)
    {
        if (!await _repository.DeleteAsync(request.Id, cancellationToken))
            return new OperationResult().AddError("Registration not found.");
        return new OperationResult();
    }
}
