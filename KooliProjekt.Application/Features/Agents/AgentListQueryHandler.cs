using KooliProjekt.Application.Infrastructure.Paging;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Agents;

public class AgentListQueryHandler : IRequestHandler<AgentListQuery, OperationResult<PagedResult<AgentDto>>>
{
    private readonly IAgentRepository _repository;

    public AgentListQueryHandler(IAgentRepository repository)
    {
        _repository = repository;
    }

    public async Task<OperationResult<PagedResult<AgentDto>>> Handle(AgentListQuery request, CancellationToken cancellationToken)
    {
        var page = await _repository.ListAsync(request.Page, request.PageSize, cancellationToken);
        return new OperationResult<PagedResult<AgentDto>>(page.Map(AgentDto.FromEntity));
    }
}
