using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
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
    private readonly ApplicationDbContext _dbContext;

    public AgentSaveCommandHandler(ApplicationDbContext dbContext) => _dbContext = dbContext;

    public async Task<OperationResult<AgentDto>> Handle(AgentSaveCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Agent;
        var entity = dto.AgentId == 0
            ? new Agent()
            : await _dbContext.Agents.FindAsync(new object[] { dto.AgentId }, cancellationToken);

        if (entity == null)
            return new OperationResult<AgentDto>().AddError("Agent not found.");

        entity.Name = dto.Name;
        entity.Email = dto.Email;
        entity.Role = dto.Role;
        if (dto.AgentId == 0)
            _dbContext.Agents.Add(entity);

        await _dbContext.SaveChangesAsync(cancellationToken);
        dto.AgentId = entity.AgentId;
        return new OperationResult<AgentDto>(dto);
    }
}

public class AgentDeleteCommandHandler : IRequestHandler<AgentDeleteCommand, OperationResult>
{
    private readonly ApplicationDbContext _dbContext;

    public AgentDeleteCommandHandler(ApplicationDbContext dbContext) => _dbContext = dbContext;

    public async Task<OperationResult> Handle(AgentDeleteCommand request, CancellationToken cancellationToken)
    {
        var entity = await _dbContext.Agents.FindAsync(new object[] { request.Id }, cancellationToken);
        if (entity == null)
            return new OperationResult().AddError("Agent not found.");

        _dbContext.Agents.Remove(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return new OperationResult();
    }
}
