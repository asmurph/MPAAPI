using System.ComponentModel.DataAnnotations;

namespace MPAAPI.Models;

public sealed class CaseVersion
{
    [Key]
    public long CaseVersionId { get; set; }

    public Guid CaseId { get; set; }
    public int VersionNumber { get; set; }
    public string ChangeType { get; set; } = string.Empty;
    public string SnapshotJson { get; set; } = string.Empty;
    public string? ChangeReason { get; set; }
    public string ChangedBy { get; set; } = string.Empty;
    public DateTime ChangedAt { get; set; }

    public CaseRecord? Case { get; set; }
}