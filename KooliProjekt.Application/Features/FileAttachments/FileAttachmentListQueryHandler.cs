using System;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Paging;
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
        if (request.EventId <= 0 ||
            request.UploadDateFrom > request.UploadDateTo)
        {
            return new OperationResult<PagedResult<FileAttachmentDto>>(
                PagedResult<FileAttachmentDto>.Empty(request.PageSize, request.Page));
        }

        var filename = request.Filename?.Trim();
        var fileType = request.FileType?.Trim();
        var from = request.UploadDateFrom?.ToDateTime(TimeOnly.MinValue);
        var toExclusive = DateRange.EndExclusive(request.UploadDateTo);

        var page = await _repository.ListAsync(request.Page, request.PageSize, cancellationToken,
            entity => (request.EventId == null || entity.EventId == request.EventId) &&
                (string.IsNullOrEmpty(filename) || entity.Filename.Contains(filename)) &&
                (string.IsNullOrEmpty(fileType) || entity.FileType == fileType) &&
                (from == null || entity.UploadTime >= from) &&
                (toExclusive == null || entity.UploadTime < toExclusive));

        return new OperationResult<PagedResult<FileAttachmentDto>>(page.Map(FileAttachmentDto.FromEntity));
    }
}
