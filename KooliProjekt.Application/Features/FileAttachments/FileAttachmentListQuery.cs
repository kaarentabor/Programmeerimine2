using System;
using System.ComponentModel.DataAnnotations;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.FileAttachments;

public class FileAttachmentListQuery : IRequest<OperationResult<PagedResult<FileAttachmentDto>>>
{
    [Range(1, int.MaxValue)]
    public int Page { get; set; } = 1;
    [Range(1, 100)]
    public int PageSize { get; set; } = 10;

    public int? EventId { get; set; }
    public string Filename { get; set; }
    public string FileType { get; set; }
    public DateOnly? UploadDateFrom { get; set; }
    public DateOnly? UploadDateTo { get; set; }
}
