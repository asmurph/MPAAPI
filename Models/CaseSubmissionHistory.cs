using System.ComponentModel.DataAnnotations;

namespace MPAAPI.Models;

public sealed class CaseSubmissionHistory
{
    [Key]
    public long SubmissionEventId { get; set; }

    public Guid CaseId { get; set; }
    public string FromStatus { get; set; } = string.Empty;
    public string ToStatus { get; set; } = string.Empty;
    public int CaseVersionNumber { get; set; }
    public string PerformedBy { get; set; } = string.Empty;
    public DateTime PerformedAt { get; set; }
    public string? Notes { get; set; }

    public CaseRecord? Case { get; set; }
    public CaseVersion? CaseVersion { get; set; }
}