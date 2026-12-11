using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Paging;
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
        if (request.EventId <= 0 ||
            request.TransactionId <= 0 ||
            request.RegistrationDateFrom > request.RegistrationDateTo)
        {
            return new OperationResult<PagedResult<RegistrationDto>>(
                PagedResult<RegistrationDto>.Empty(request.PageSize, request.Page));
        }

        var status = request.Status?.Trim();
        var from = request.RegistrationDateFrom?.ToDateTime(TimeOnly.MinValue);
        var toExclusive = DateRange.EndExclusive(request.RegistrationDateTo);

        var page = await _repository.ListAsync(request.Page, request.PageSize, cancellationToken,
            entity => (request.EventId == null || entity.EventId == request.EventId) &&
                (request.TransactionId == null || entity.TransactionId == request.TransactionId) &&
                (string.IsNullOrEmpty(status) || entity.Status == status) &&
                (from == null || entity.RegistrationTime >= from) &&
                (toExclusive == null || entity.RegistrationTime < toExclusive) &&
                (request.HasPayments == null || request.HasPayments == entity.Payments.Any()));

        return new OperationResult<PagedResult<RegistrationDto>>(page.Map(RegistrationDto.FromEntity));
    }
}
