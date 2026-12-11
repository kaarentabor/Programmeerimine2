using KooliProjekt.Application.Infrastructure.Paging;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.FileAttachments;

public class FileAttachmentListQueryHandler : IRequestHandler<FileAttachmentListQuery, OperationResult<PagedResult<FileAttachmentDto>>>
{
    private readonly IFileAttachmentRepository _repository;

    public FileAttachmentListQueryHandler(IFileAttachmentRepository repository)
    {
        _repository = repository;
    }

    public async Task<OperationResult<PagedResult<FileAttachmentDto>>> Handle(FileAttachmentListQuery request, CancellationToken cancellationToken)
    {
        var page = await _repository.ListAsync(request.Page, request.PageSize, cancellationToken);
        return new OperationResult<PagedResult<FileAttachmentDto>>(page.Map(FileAttachmentDto.FromEntity));
    }
}
