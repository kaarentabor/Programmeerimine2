using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Clients;

public class ClientSaveCommand : IRequest<OperationResult<ClientDto>>, ITransactional
{
    public ClientDto Client { get; set; } = new();
}

public class ClientDeleteCommand : IRequest<OperationResult>, ITransactional
{
    public int Id { get; set; }
}

public class ClientSaveCommandHandler : IRequestHandler<ClientSaveCommand, OperationResult<ClientDto>>
{
    private readonly IClientRepository _repository;

    public ClientSaveCommandHandler(IUnitOfWork unitOfWork) => _repository = unitOfWork.Clients;

    public async Task<OperationResult<ClientDto>> Handle(ClientSaveCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Client;
        var entity = dto.ClientId == 0
            ? new Client()
            : await _repository.FindForUpdateAsync(dto.ClientId, cancellationToken);
        if (entity == null)
            return new OperationResult<ClientDto>().AddError("Client not found.");

        entity.Name = dto.Name;
        entity.Email = dto.Email;
        entity.Phone = dto.Phone;
        if (dto.ClientId == 0)
            await _repository.AddAsync(entity, cancellationToken);
        else
            await _repository.UpdateAsync(entity, cancellationToken);
        return new OperationResult<ClientDto>(ClientDto.FromEntity(entity));
    }
}

public class ClientDeleteCommandHandler : IRequestHandler<ClientDeleteCommand, OperationResult>
{
    private readonly IClientRepository _repository;

    public ClientDeleteCommandHandler(IUnitOfWork unitOfWork) => _repository = unitOfWork.Clients;

    public async Task<OperationResult> Handle(ClientDeleteCommand request, CancellationToken cancellationToken)
    {
        if (!await _repository.DeleteAsync(request.Id, cancellationToken))
            return new OperationResult().AddError("Client not found.");
        return new OperationResult();
    }
}
