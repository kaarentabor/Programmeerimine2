using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Agents;

public class AgentSaveCommand : IRequest<OperationResult<AgentDto>>, ITransactional
{
    public AgentDto Agent { get; set; } = new();
}

public class AgentDeleteCommand : IRequest<OperationResult>, ITransactional
{
    public int Id { get; set; }
}

public class AgentSaveCommandHandler : IRequestHandler<AgentSaveCommand, OperationResult<AgentDto>>
{
    private readonly IAgentRepository _repository;

    public AgentSaveCommandHandler(IUnitOfWork unitOfWork) => _repository = unitOfWork.Agents;

    public async Task<OperationResult<AgentDto>> Handle(AgentSaveCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Agent;
        var entity = dto.AgentId == 0
            ? new Agent()
            : await _repository.FindForUpdateAsync(dto.AgentId, cancellationToken);

        if (entity == null)
            return new OperationResult<AgentDto>().AddError("Agent not found.");

        entity.Name = dto.Name;
        entity.Email = dto.Email;
        entity.Role = dto.Role;
        if (dto.AgentId == 0)
            await _repository.AddAsync(entity, cancellationToken);
        else
            await _repository.UpdateAsync(entity, cancellationToken);
        return new OperationResult<AgentDto>(AgentDto.FromEntity(entity));
    }
}

public class AgentDeleteCommandHandler : IRequestHandler<AgentDeleteCommand, OperationResult>
{
    private readonly IAgentRepository _repository;

    public AgentDeleteCommandHandler(IUnitOfWork unitOfWork) => _repository = unitOfWork.Agents;

    public async Task<OperationResult> Handle(AgentDeleteCommand request, CancellationToken cancellationToken)
    {
        if (!await _repository.DeleteAsync(request.Id, cancellationToken))
            return new OperationResult().AddError("Agent not found.");

        return new OperationResult();
    }
}
