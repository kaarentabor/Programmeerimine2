using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Data;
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
    private readonly ApplicationDbContext _dbContext;

    public EventSaveCommandHandler(ApplicationDbContext dbContext) => _dbContext = dbContext;

    public async Task<OperationResult<EventDto>> Handle(EventSaveCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Event;
        var entity = dto.EventId == 0
            ? new Event()
            : await _dbContext.Events.FindAsync(new object[] { dto.EventId }, cancellationToken);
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
            _dbContext.Events.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
        dto.EventId = entity.EventId;
        return new OperationResult<EventDto>(dto);
    }
}

public class EventDeleteCommandHandler : IRequestHandler<EventDeleteCommand, OperationResult>
{
    private readonly ApplicationDbContext _dbContext;

    public EventDeleteCommandHandler(ApplicationDbContext dbContext) => _dbContext = dbContext;

    public async Task<OperationResult> Handle(EventDeleteCommand request, CancellationToken cancellationToken)
    {
        var entity = await _dbContext.Events.FindAsync(new object[] { request.Id }, cancellationToken);
        if (entity == null)
            return new OperationResult().AddError("Event not found.");
        _dbContext.Events.Remove(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return new OperationResult();
    }
}
