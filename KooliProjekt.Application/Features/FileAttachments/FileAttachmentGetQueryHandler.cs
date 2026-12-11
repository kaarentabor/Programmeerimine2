using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.FileAttachments;

public class FileAttachmentGetQueryHandler : IRequestHandler<FileAttachmentGetQuery, OperationResult<FileAttachmentDto>>
{
    private readonly IFileAttachmentRepository _repository;

    public FileAttachmentGetQueryHandler(IFileAttachmentRepository repository)
    {
        _repository = repository;
    }

    public async Task<OperationResult<FileAttachmentDto>> Handle(FileAttachmentGetQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        var value = entity == null ? null : FileAttachmentDto.FromEntity(entity);
        return new OperationResult<FileAttachmentDto>(value);
    }
}
