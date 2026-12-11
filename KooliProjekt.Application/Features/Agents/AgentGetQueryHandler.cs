using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Agents;

public class AgentGetQueryHandler : IRequestHandler<AgentGetQuery, OperationResult<AgentDto>>
{
    private readonly IAgentRepository _repository;

    public AgentGetQueryHandler(IAgentRepository repository)
    {
        _repository = repository;
    }

    public async Task<OperationResult<AgentDto>> Handle(AgentGetQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        var value = entity == null ? null : AgentDto.FromEntity(entity);
        return new OperationResult<AgentDto>(value);
    }
}
