using System.ComponentModel.DataAnnotations;

namespace MPAAPI.Models;

public sealed class Attachment
{
    [Key]
    public Guid AttachmentId { get; set; }

    public Guid CaseId { get; set; }
    public string OriginalFileName { get; set; } = string.Empty;
    public string? ContentType { get; set; }
    public int CurrentFileVersion { get; set; }
    public string UploadedBy { get; set; } = string.Empty;
    public DateTime UploadedAt { get; set; }
    public bool IsDeleted { get; set; }
    public string? DeletedBy { get; set; }
    public DateTime? DeletedAt { get; set; }

    public CaseRecord? Case { get; set; }
    public ICollection<CaseFileVersion> FileVersions { get; set; } = new List<CaseFileVersion>();
}