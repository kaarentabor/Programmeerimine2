using KooliProjekt.Application.Infrastructure.Paging;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Events;

public class EventListQueryHandler : IRequestHandler<EventListQuery, OperationResult<PagedResult<EventDto>>>
{
    private readonly IEventRepository _repository;

    public EventListQueryHandler(IEventRepository repository)
    {
        _repository = repository;
    }

    public async Task<OperationResult<PagedResult<EventDto>>> Handle(EventListQuery request, CancellationToken cancellationToken)
    {
        var page = await _repository.ListAsync(request.Page, request.PageSize, cancellationToken);
        return new OperationResult<PagedResult<EventDto>>(page.Map(EventDto.FromEntity));
    }
}
