using System.ComponentModel.DataAnnotations;

namespace MPAAPI.Models;

public sealed class CaseRecord
{
    [Key]
    public Guid CaseId { get; set; }

    public long CaseNumber { get; set; }

    public string? RequestType { get; set; }
    public string? Priority { get; set; }
    public string? WorkType { get; set; }
    public string? CaseTitle { get; set; }
    public string? RequestSource { get; set; }
    public DateOnly? DateReceived { get; set; }
    public string? RequestedBy { get; set; }
    public string? CodeMode { get; set; }
    public string? Manufacturer { get; set; }
    public string? ProductName { get; set; }
    public string? SiteOfService { get; set; }
    public bool? Urgent { get; set; }
    public bool? ClinicalJudgment { get; set; }
    public bool? NovelTechnology { get; set; }
    public bool? MethodologyChanges { get; set; }
    public string? RoutingRationale { get; set; }
    public bool? NotifyTeams { get; set; }
    public bool? LockRouting { get; set; }
    public string? IssueSummary { get; set; }
    public string? CptHcpcsCode { get; set; }
    public string? Descriptor { get; set; }
    public string? ParentheticalCptInstruction { get; set; }
    public DateOnly? EffectiveDate { get; set; }
    public string? RecordAction { get; set; }
    public DateOnly? RevisionDate { get; set; }
    public string? Jurisdiction { get; set; }
    public string? State { get; set; }
    public string? AdditionalStates { get; set; }
    public string? Locality { get; set; }
    public string? LOB { get; set; }
    public string? PricingCategory { get; set; }
    public string? AttachmentReference { get; set; }
    public string? AssignedStaff { get; set; }
    public DateOnly? DueDate { get; set; }
    public string? Status { get; set; }
    public string? FacilityAllowance { get; set; }
    public string? NonFacilityAllowance { get; set; }
    public string? Modifier { get; set; }
    public string? AdditionalModifiers { get; set; }
    public string? ComparatorCodes { get; set; }
    public decimal? WorkRVU { get; set; }
    public decimal? PERVU { get; set; }
    public decimal? MPRVU { get; set; }
    public string? GlobalDays { get; set; }
    public string? CalculationMethodology { get; set; }
    public string? SpecialInstructions { get; set; }
    public DateOnly? DecisionDate { get; set; }
    public string? ApprovalStatus { get; set; }
    public string? ApproverName { get; set; }
    public string? ApprovalRationale { get; set; }
    public DateOnly? ApprovalDate { get; set; }
    public string? Frequency { get; set; }
    public string? Revision { get; set; }

    public string SubmissionStatus { get; set; } = "Draft";
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string? UpdatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? SubmittedBy { get; set; }
    public DateTime? SubmittedAt { get; set; }
    public int CurrentVersion { get; set; }

    [Timestamp]
    public byte[] RowVersion { get; set; } = [];

    public ICollection<CaseVersion> Versions { get; set; } = new List<CaseVersion>();
    public ICollection<CaseWorkPortion> WorkPortions { get; set; } = new List<CaseWorkPortion>();
    public ICollection<Attachment> Attachments { get; set; } = new List<Attachment>();
    public ICollection<CaseSubmissionHistory> SubmissionEvents { get; set; } = new List<CaseSubmissionHistory>();
}