using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Paging;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories;

public class FileAttachmentRepository : BaseRepository<FileAttachment>, IFileAttachmentRepository
{
    public FileAttachmentRepository(ApplicationDbContext dbContext) : base(dbContext, nameof(FileAttachment.FileId))
    {
    }

    public override Task<FileAttachment> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return GetByIdAsync(WithRelatedData(), id, cancellationToken);
    }

    public override Task<PagedResult<FileAttachment>> ListAsync(int page, int pageSize, CancellationToken cancellationToken,
        Expression<Func<FileAttachment, bool>> filter = null)
    {
        return ListAsync(WithRelatedData(), page, pageSize, cancellationToken, filter);
    }

    private IQueryable<FileAttachment> WithRelatedData()
    {
        return Entities
            .Include(entity => entity.Event);
    }
}
