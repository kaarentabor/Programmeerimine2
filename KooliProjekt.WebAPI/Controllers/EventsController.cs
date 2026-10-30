using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Features.Events;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace KooliProjekt.WebAPI.Controllers;

public class EventsController : ApiControllerBase
{
    private readonly IMediator _mediator;

    public EventsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] EventListQuery query, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(query, cancellationToken);
        return Result(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new EventGetQuery { Id = id }, cancellationToken);
        return Result(result);
    }

    [HttpPost("save")]
    public async Task<IActionResult> Save([FromBody] EventDto @event, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new EventSaveCommand { Event = @event }, cancellationToken);
        return Result(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new EventDeleteCommand { Id = id }, cancellationToken);
        return Result(result);
    }
}