using System.ComponentModel.DataAnnotations;

namespace MPAAPI.Models;

public sealed class CaseFileVersion
{
    [Key]
    public long CaseFileVersionId { get; set; }

    public Guid AttachmentId { get; set; }
    public int FileVersionNumber { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string? ContentType { get; set; }
    public long FileSizeBytes { get; set; }
    public byte[] FileSha256 { get; set; } = [];
    public byte[] FileContent { get; set; } = [];
    public string? VersionComment { get; set; }
    public string UploadedBy { get; set; } = string.Empty;
    public DateTime UploadedAt { get; set; }

    public Attachment? Attachment { get; set; }
}