using System;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Features.FileAttachments;

public class FileAttachmentDto
{
    public string EventTitle { get; set; }
    public int FileId { get; set; }
    public int EventId { get; set; }
    public string Filename { get; set; }
    public string FileType { get; set; }
    public DateTime UploadTime { get; set; }

    internal static FileAttachmentDto FromEntity(FileAttachment entity) => new()
    {
        EventTitle = entity.Event.Title,
        FileId = entity.FileId,
        EventId = entity.EventId,
        Filename = entity.Filename,
        FileType = entity.FileType,
        UploadTime = entity.UploadTime
    };
}
