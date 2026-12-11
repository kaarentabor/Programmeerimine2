using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Clients;

public class ClientGetQueryHandler : IRequestHandler<ClientGetQuery, OperationResult<ClientDto>>
{
    private readonly IClientRepository _repository;

    public ClientGetQueryHandler(IClientRepository repository)
    {
        _repository = repository;
    }

    public async Task<OperationResult<ClientDto>> Handle(ClientGetQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        var value = entity == null ? null : ClientDto.FromEntity(entity);
        return new OperationResult<ClientDto>(value);
    }
}
