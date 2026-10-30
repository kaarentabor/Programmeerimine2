using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Features.Payments;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace KooliProjekt.WebAPI.Controllers;

public class PaymentsController : ApiControllerBase
{
    private readonly IMediator _mediator;

    public PaymentsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] PaymentListQuery query, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(query, cancellationToken);
        return Result(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new PaymentGetQuery { Id = id }, cancellationToken);
        return Result(result);
    }

    [HttpPost("save")]
    public async Task<IActionResult> Save([FromBody] PaymentDto payment, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new PaymentSaveCommand { Payment = payment }, cancellationToken);
        return Result(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new PaymentDeleteCommand { Id = id }, cancellationToken);
        return Result(result);
    }
}