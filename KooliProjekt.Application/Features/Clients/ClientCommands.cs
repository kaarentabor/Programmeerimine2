using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Clients;

public class ClientSaveCommand : IRequest<OperationResult<ClientDto>>, ITransactional
{
    public ClientDto Client { get; set; } = new();
}

public class ClientDeleteCommand : IRequest<OperationResult>, ITransactional
{
    public int Id { get; set; }
}

public class ClientSaveCommandHandler : IRequestHandler<ClientSaveCommand, OperationResult<ClientDto>>
{
    private readonly ApplicationDbContext _dbContext;

    public ClientSaveCommandHandler(ApplicationDbContext dbContext) => _dbContext = dbContext;

    public async Task<OperationResult<ClientDto>> Handle(ClientSaveCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Client;
        var entity = dto.ClientId == 0
            ? new Client()
            : await _dbContext.Clients.FindAsync(new object[] { dto.ClientId }, cancellationToken);
        if (entity == null)
            return new OperationResult<ClientDto>().AddError("Client not found.");

        entity.Name = dto.Name;
        entity.Email = dto.Email;
        entity.Phone = dto.Phone;
        if (dto.ClientId == 0)
            _dbContext.Clients.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
        dto.ClientId = entity.ClientId;
        return new OperationResult<ClientDto>(dto);
    }
}

public class ClientDeleteCommandHandler : IRequestHandler<ClientDeleteCommand, OperationResult>
{
    private readonly ApplicationDbContext _dbContext;

    public ClientDeleteCommandHandler(ApplicationDbContext dbContext) => _dbContext = dbContext;

    public async Task<OperationResult> Handle(ClientDeleteCommand request, CancellationToken cancellationToken)
    {
        var entity = await _dbContext.Clients.FindAsync(new object[] { request.Id }, cancellationToken);
        if (entity == null)
            return new OperationResult().AddError("Client not found.");
        _dbContext.Clients.Remove(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return new OperationResult();
    }
}
