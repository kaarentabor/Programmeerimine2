using System.ComponentModel.DataAnnotations;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Clients;

public class ClientListQuery : IRequest<OperationResult<PagedResult<ClientDto>>>
{
    [Range(1, int.MaxValue)]
    public int Page { get; set; } = 1;
    [Range(1, 100)]
    public int PageSize { get; set; } = 10;

    public int? ClientId { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public bool? HasPhone { get; set; }
}
