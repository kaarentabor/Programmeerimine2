using KooliProjekt.Application.Infrastructure.Paging;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Clients;

public class ClientListQueryHandler : IRequestHandler<ClientListQuery, OperationResult<PagedResult<ClientDto>>>
{
    private readonly IClientRepository _repository;

    public ClientListQueryHandler(IClientRepository repository)
    {
        _repository = repository;
    }

    public async Task<OperationResult<PagedResult<ClientDto>>> Handle(ClientListQuery request, CancellationToken cancellationToken)
    {
        var page = await _repository.ListAsync(request.Page, request.PageSize, cancellationToken);
        return new OperationResult<PagedResult<ClientDto>>(page.Map(ClientDto.FromEntity));
    }
}
