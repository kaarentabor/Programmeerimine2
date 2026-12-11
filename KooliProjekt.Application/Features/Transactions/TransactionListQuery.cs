using System;
using System.ComponentModel.DataAnnotations;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Transactions;

public class TransactionListQuery : IRequest<OperationResult<PagedResult<TransactionDto>>>
{
    [Range(1, int.MaxValue)]
    public int Page { get; set; } = 1;
    [Range(1, 100)]
    public int PageSize { get; set; } = 10;

    public string Name { get; set; }
    public int? ClientId { get; set; }
    public string PaymentMethod { get; set; }
    public DateOnly? StartTimeFrom { get; set; }
    public DateOnly? StartTimeTo { get; set; }
    public decimal? TotalPriceMin { get; set; }
    public decimal? TotalPriceMax { get; set; }
    public bool? HasOutstandingAmount { get; set; }
}
