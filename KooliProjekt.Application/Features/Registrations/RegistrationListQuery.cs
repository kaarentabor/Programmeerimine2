using System;
using System.ComponentModel.DataAnnotations;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Registrations;

public class RegistrationListQuery : IRequest<OperationResult<PagedResult<RegistrationDto>>>
{
    [Range(1, int.MaxValue)]
    public int Page { get; set; } = 1;
    [Range(1, 100)]
    public int PageSize { get; set; } = 10;

    public int? EventId { get; set; }
    public int? TransactionId { get; set; }
    public string Status { get; set; }
    public DateOnly? RegistrationDateFrom { get; set; }
    public DateOnly? RegistrationDateTo { get; set; }
    public bool? HasPayments { get; set; }
}
