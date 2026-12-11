using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Events;

public class EventSaveCommand : IRequest<OperationResult<EventDto>>, ITransactional
{
    public EventDto Event { get; set; } = new();
}

public class EventDeleteCommand : IRequest<OperationResult>, ITransactional
{
    public int Id { get; set; }
}

public class EventSaveCommandHandler : IRequestHandler<EventSaveCommand, OperationResult<EventDto>>
{
    private readonly IEventRepository _repository;

    public EventSaveCommandHandler(IUnitOfWork unitOfWork) => _repository = unitOfWork.Events;

    public async Task<OperationResult<EventDto>> Handle(EventSaveCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Event;
        var entity = dto.EventId == 0
            ? new Event()
            : await _repository.FindForUpdateAsync(dto.EventId, cancellationToken);
        if (entity == null)
            return new OperationResult<EventDto>().AddError("Event not found.");

        entity.ClientId = dto.ClientId;
        entity.EventTypeId = dto.EventTypeId;
        entity.InvoiceNumber = dto.InvoiceNumber;
        entity.Summary = dto.Summary;
        entity.StartDate = dto.StartDate;
        entity.EndDate = dto.EndDate;
        entity.EventPlace = dto.EventPlace;
        entity.Status = dto.Status;
        entity.Title = dto.Title;
        if (dto.EventId == 0)
            await _repository.AddAsync(entity, cancellationToken);
        else
            await _repository.UpdateAsync(entity, cancellationToken);
        var saved = await _repository.GetByIdAsync(entity.EventId, cancellationToken);
        return new OperationResult<EventDto>(EventDto.FromEntity(saved));
    }
}

public class EventDeleteCommandHandler : IRequestHandler<EventDeleteCommand, OperationResult>
{
    private readonly IEventRepository _repository;

    public EventDeleteCommandHandler(IUnitOfWork unitOfWork) => _repository = unitOfWork.Events;

    public async Task<OperationResult> Handle(EventDeleteCommand request, CancellationToken cancellationToken)
    {
        if (!await _repository.DeleteAsync(request.Id, cancellationToken))
            return new OperationResult().AddError("Event not found.");
        return new OperationResult();
    }
}
