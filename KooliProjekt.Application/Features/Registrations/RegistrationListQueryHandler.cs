using KooliProjekt.Application.Infrastructure.Paging;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Registrations;

public class RegistrationListQueryHandler : IRequestHandler<RegistrationListQuery, OperationResult<PagedResult<RegistrationDto>>>
{
    private readonly IRegistrationRepository _repository;

    public RegistrationListQueryHandler(IRegistrationRepository repository)
    {
        _repository = repository;
    }

    public async Task<OperationResult<PagedResult<RegistrationDto>>> Handle(RegistrationListQuery request, CancellationToken cancellationToken)
    {
        var page = await _repository.ListAsync(request.Page, request.PageSize, cancellationToken);
        return new OperationResult<PagedResult<RegistrationDto>>(page.Map(RegistrationDto.FromEntity));
    }
}
