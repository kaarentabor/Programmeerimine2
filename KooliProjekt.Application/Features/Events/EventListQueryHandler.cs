using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Paging;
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
        if (request.ClientId <= 0 ||
            request.StartDateFrom > request.StartDateTo)
        {
            return new OperationResult<PagedResult<EventDto>>(
                PagedResult<EventDto>.Empty(request.PageSize, request.Page));
        }

        var title = request.Title?.Trim();
        var status = request.Status?.Trim();
        var from = request.StartDateFrom?.ToDateTime(TimeOnly.MinValue);
        var toExclusive = DateRange.EndExclusive(request.StartDateTo);

        var page = await _repository.ListAsync(request.Page, request.PageSize, cancellationToken,
            entity => (string.IsNullOrEmpty(title) || entity.Title.Contains(title)) &&
                (request.ClientId == null || entity.ClientId == request.ClientId) &&
                (request.EventTypeId == null || entity.EventTypeId == request.EventTypeId) &&
                (string.IsNullOrEmpty(status) || entity.Status == status) &&
                (from == null || entity.StartDate >= from) &&
                (toExclusive == null || entity.StartDate < toExclusive) &&
                (request.HasRegistrations == null || request.HasRegistrations == entity.Registrations.Any()));

        return new OperationResult<PagedResult<EventDto>>(page.Map(EventDto.FromEntity));
    }
}
