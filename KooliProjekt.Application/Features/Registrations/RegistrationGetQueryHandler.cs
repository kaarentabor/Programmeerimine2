using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Registrations;

public class RegistrationGetQueryHandler : IRequestHandler<RegistrationGetQuery, OperationResult<RegistrationDto>>
{
    private readonly IRegistrationRepository _repository;

    public RegistrationGetQueryHandler(IRegistrationRepository repository)
    {
        _repository = repository;
    }

    public async Task<OperationResult<RegistrationDto>> Handle(RegistrationGetQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        var value = entity == null ? null : RegistrationDto.FromEntity(entity);
        return new OperationResult<RegistrationDto>(value);
    }
}
