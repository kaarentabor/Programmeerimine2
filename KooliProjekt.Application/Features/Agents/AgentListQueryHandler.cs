using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Paging;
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
        if (request.AgentId <= 0)
        {
            return new OperationResult<PagedResult<AgentDto>>(
                PagedResult<AgentDto>.Empty(request.PageSize, request.Page));
        }

        var name = request.Name?.Trim();
        var email = request.Email?.Trim();
        var role = request.Role?.Trim();

        var page = await _repository.ListAsync(request.Page, request.PageSize, cancellationToken,
            entity => (request.AgentId == null || entity.AgentId == request.AgentId) &&
                (string.IsNullOrEmpty(name) || entity.Name.Contains(name)) &&
                (string.IsNullOrEmpty(email) || entity.Email.Contains(email)) &&
                (string.IsNullOrEmpty(role) || entity.Role == role));

        return new OperationResult<PagedResult<AgentDto>>(page.Map(AgentDto.FromEntity));
    }
}
