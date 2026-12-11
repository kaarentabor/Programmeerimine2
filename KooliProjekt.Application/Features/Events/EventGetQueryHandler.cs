using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Events;

public class EventGetQueryHandler : IRequestHandler<EventGetQuery, OperationResult<EventDto>>
{
    private readonly IEventRepository _repository;

    public EventGetQueryHandler(IEventRepository repository)
    {
        _repository = repository;
    }

    public async Task<OperationResult<EventDto>> Handle(EventGetQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        var value = entity == null ? null : EventDto.FromEntity(entity);
        return new OperationResult<EventDto>(value);
    }
}
