using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Paging;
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
        if (request.ClientId <= 0)
        {
            return new OperationResult<PagedResult<ClientDto>>(
                PagedResult<ClientDto>.Empty(request.PageSize, request.Page));
        }

        var name = request.Name?.Trim();
        var email = request.Email?.Trim();

        var page = await _repository.ListAsync(request.Page, request.PageSize, cancellationToken,
            entity => (request.ClientId == null || entity.ClientId == request.ClientId) &&
                (string.IsNullOrEmpty(name) || entity.Name.Contains(name)) &&
                (string.IsNullOrEmpty(email) || entity.Email.Contains(email)) &&
                (request.HasPhone == null || request.HasPhone == !string.IsNullOrWhiteSpace(entity.Phone)));

        return new OperationResult<PagedResult<ClientDto>>(page.Map(ClientDto.FromEntity));
    }
}
