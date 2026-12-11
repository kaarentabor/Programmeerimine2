using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.FileAttachments;

public class FileAttachmentSaveCommand : IRequest<OperationResult<FileAttachmentDto>>, ITransactional
{
    public FileAttachmentDto FileAttachment { get; set; } = new();
}

public class FileAttachmentDeleteCommand : IRequest<OperationResult>, ITransactional
{
    public int Id { get; set; }
}

public class FileAttachmentSaveCommandHandler : IRequestHandler<FileAttachmentSaveCommand, OperationResult<FileAttachmentDto>>
{
    private readonly IFileAttachmentRepository _repository;

    public FileAttachmentSaveCommandHandler(IUnitOfWork unitOfWork) => _repository = unitOfWork.FileAttachments;

    public async Task<OperationResult<FileAttachmentDto>> Handle(FileAttachmentSaveCommand request, CancellationToken cancellationToken)
    {
        var dto = request.FileAttachment;
        var entity = dto.FileId == 0
            ? new FileAttachment()
            : await _repository.FindForUpdateAsync(dto.FileId, cancellationToken);
        if (entity == null)
            return new OperationResult<FileAttachmentDto>().AddError("File attachment not found.");

        entity.EventId = dto.EventId;
        entity.Filename = dto.Filename;
        entity.FileType = dto.FileType;
        entity.UploadTime = dto.UploadTime;
        if (dto.FileId == 0)
            await _repository.AddAsync(entity, cancellationToken);
        else
            await _repository.UpdateAsync(entity, cancellationToken);
        var saved = await _repository.GetByIdAsync(entity.FileId, cancellationToken);
        return new OperationResult<FileAttachmentDto>(FileAttachmentDto.FromEntity(saved));
    }
}

public class FileAttachmentDeleteCommandHandler : IRequestHandler<FileAttachmentDeleteCommand, OperationResult>
{
    private readonly IFileAttachmentRepository _repository;

    public FileAttachmentDeleteCommandHandler(IUnitOfWork unitOfWork) => _repository = unitOfWork.FileAttachments;

    public async Task<OperationResult> Handle(FileAttachmentDeleteCommand request, CancellationToken cancellationToken)
    {
        if (!await _repository.DeleteAsync(request.Id, cancellationToken))
            return new OperationResult().AddError("File attachment not found.");
        return new OperationResult();
    }
}
