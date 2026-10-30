using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Features.Transactions;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace KooliProjekt.WebAPI.Controllers;

public class TransactionsController : ApiControllerBase
{
    private readonly IMediator _mediator;

    public TransactionsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] TransactionListQuery query, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(query, cancellationToken);
        return Result(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new TransactionGetQuery { Id = id }, cancellationToken);
        return Result(result);
    }

    [HttpPost("save")]
    public async Task<IActionResult> Save([FromBody] TransactionDto transaction, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new TransactionSaveCommand { Transaction = transaction }, cancellationToken);
        return Result(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new TransactionDeleteCommand { Id = id }, cancellationToken);
        return Result(result);
    }
}