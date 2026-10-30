using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Data;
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
    private readonly ApplicationDbContext _dbContext;

    public FileAttachmentSaveCommandHandler(ApplicationDbContext dbContext) => _dbContext = dbContext;

    public async Task<OperationResult<FileAttachmentDto>> Handle(FileAttachmentSaveCommand request, CancellationToken cancellationToken)
    {
        var dto = request.FileAttachment;
        var entity = dto.FileId == 0
            ? new FileAttachment()
            : await _dbContext.FileAttachments.FindAsync(new object[] { dto.FileId }, cancellationToken);
        if (entity == null)
            return new OperationResult<FileAttachmentDto>().AddError("File attachment not found.");

        entity.EventId = dto.EventId;
        entity.Filename = dto.Filename;
        entity.FileType = dto.FileType;
        entity.UploadTime = dto.UploadTime;
        if (dto.FileId == 0)
            _dbContext.FileAttachments.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
        dto.FileId = entity.FileId;
        return new OperationResult<FileAttachmentDto>(dto);
    }
}

public class FileAttachmentDeleteCommandHandler : IRequestHandler<FileAttachmentDeleteCommand, OperationResult>
{
    private readonly ApplicationDbContext _dbContext;

    public FileAttachmentDeleteCommandHandler(ApplicationDbContext dbContext) => _dbContext = dbContext;

    public async Task<OperationResult> Handle(FileAttachmentDeleteCommand request, CancellationToken cancellationToken)
    {
        var entity = await _dbContext.FileAttachments.FindAsync(new object[] { request.Id }, cancellationToken);
        if (entity == null)
            return new OperationResult().AddError("File attachment not found.");
        _dbContext.FileAttachments.Remove(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return new OperationResult();
    }
}
