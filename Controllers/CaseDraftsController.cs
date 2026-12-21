using System.Text.Json;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MPAAPI.Data;
using MPAAPI.Models;

namespace MPAAPI.Controllers;

[ApiController]
[Authorize]
[Route("api/cases")]
public sealed class CaseDraftsController(AppDbContext db) : ControllerBase
{
    [HttpGet("{id:guid}/draft")]
    public async Task<IActionResult> Get(Guid id, CancellationToken cancellationToken)
    {
        var item = await db.Cases.AsNoTracking().Include(x => x.WorkPortions).Include(x => x.Attachments)
            .FirstOrDefaultAsync(x => x.CaseId == id, cancellationToken);
        if (item is null) return NotFound();
        if (item.SubmissionStatus != "Draft") return Conflict("The case is not a draft.");
        return Ok(ToResponse(item));
    }

    [HttpPost("drafts")]
    public async Task<IActionResult> Create(DraftData data, CancellationToken cancellationToken)
    {
        if (!ValidPortions(data.WorkPortions)) return BadRequest("Work portion numbers must be unique and between 1 and 8.");
        var user = User.Identity?.Name ?? "UnknownUser";
        var item = new CaseRecord
        {
            CaseId = Guid.NewGuid(),
            CreatedAt = DateTime.UtcNow,
            CreatedBy = user,
            SubmissionStatus = "Draft",
            CurrentVersion = 1
        };
        Apply(item, data);
        item.Versions.Add(NewVersion(item, "Created", user));
        db.Cases.Add(item);
        await db.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = item.CaseId }, ToResponse(item));
    }

    [HttpPut("{id:guid}/draft")]
    public async Task<IActionResult> Update(Guid id, DraftData data, CancellationToken cancellationToken)
    {
        if (data.RowVersion is null || data.RowVersion.Length == 0) return BadRequest("Row version is required.");
        if (!ValidPortions(data.WorkPortions)) return BadRequest("Work portion numbers must be unique and between 1 and 8.");
        var item = await db.Cases.Include(x => x.WorkPortions)
            .FirstOrDefaultAsync(x => x.CaseId == id, cancellationToken);
        if (item is null) return NotFound();
        if (item.SubmissionStatus != "Draft") return Conflict("The case is not a draft.");
        db.Entry(item).Property(x => x.RowVersion).OriginalValue = data.RowVersion;
        var user = User.Identity?.Name ?? "UnknownUser";
        item.UpdatedAt = DateTime.UtcNow;
        item.UpdatedBy = user;
        item.CurrentVersion++;
        var numbers = (data.WorkPortions ?? []).Select(x => x.PortionNumber).ToHashSet();
        var removed = item.WorkPortions.Where(x => !numbers.Contains(x.PortionNumber)).ToArray();
        db.CaseWorkPortions.RemoveRange(removed);
        foreach (var portion in removed) item.WorkPortions.Remove(portion);
        Apply(item, data);
        db.CasesVersions.Add(NewVersion(item, "Updated", user));
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Conflict("The case changed. Reload the draft before saving.");
        }
        return Ok(ToResponse(item));
    }

    [HttpPost("{id:guid}/draft/attachments")]
    [RequestSizeLimit(26 * 1024 * 1024)]
    public async Task<IActionResult> Upload(Guid id, IFormFile file, CancellationToken cancellationToken)
    {
        var item = await db.Cases.AsNoTracking().FirstOrDefaultAsync(x => x.CaseId == id, cancellationToken);
        if (item is null) return NotFound();
        if (item.SubmissionStatus != "Draft") return Conflict("The case is not a draft.");
        if (file is null || file.Length <= 0 || file.Length > 25 * 1024 * 1024 ||
            file.FileName.Length > 260 || file.FileName != Path.GetFileName(file.FileName))
            return BadRequest("The file must have a valid name and be between 1 byte and 25 MB.");
        var extension = Path.GetExtension(file.FileName);
        string[] blocked = [".exe", ".dll", ".msi", ".bat", ".cmd", ".com", ".scr", ".ps1", ".vbs", ".js", ".jse", ".wsf", ".hta", ".html", ".htm", ".svg"];
        if (blocked.Contains(extension, StringComparer.OrdinalIgnoreCase)) return BadRequest("This file type is not allowed.");
        if (await db.Attachments.CountAsync(x => x.CaseId == id && !x.IsDeleted, cancellationToken) >= 25)
            return BadRequest("A case may have at most 25 attachments.");
        await using var content = new MemoryStream();
        await file.CopyToAsync(content, cancellationToken);
        var bytes = content.ToArray();
        var now = DateTime.UtcNow;
        var user = User.Identity?.Name ?? "UnknownUser";
        var attachment = new Attachment
        {
            AttachmentId = Guid.NewGuid(), CaseId = id, OriginalFileName = file.FileName,
            ContentType = file.ContentType?.Length <= 255 ? file.ContentType : null,
            CurrentFileVersion = 1, UploadedBy = user, UploadedAt = now
        };
        attachment.FileVersions.Add(new CaseFileVersion
        {
            AttachmentId = attachment.AttachmentId, FileVersionNumber = 1, FileName = file.FileName,
            ContentType = attachment.ContentType, FileSizeBytes = bytes.Length, FileSha256 = SHA256.HashData(bytes),
            FileContent = bytes, UploadedBy = user, UploadedAt = now
        });
        db.Attachments.Add(attachment);
        await db.SaveChangesAsync(cancellationToken);
        return Ok(new { id = attachment.AttachmentId, name = attachment.OriginalFileName });
    }

    [HttpDelete("{id:guid}/draft/attachments/{attachmentId:guid}")]
    public async Task<IActionResult> RemoveAttachment(Guid id, Guid attachmentId, CancellationToken cancellationToken)
    {
        var item = await db.Cases.AsNoTracking().FirstOrDefaultAsync(x => x.CaseId == id, cancellationToken);
        if (item is null) return NotFound();
        if (item.SubmissionStatus != "Draft") return Conflict("The case is not a draft.");
        var attachment = await db.Attachments.FirstOrDefaultAsync(x => x.CaseId == id && x.AttachmentId == attachmentId, cancellationToken);
        if (attachment is null) return NotFound();
        if (!attachment.IsDeleted)
        {
            attachment.IsDeleted = true;
            attachment.DeletedBy = User.Identity?.Name ?? "UnknownUser";
            attachment.DeletedAt = DateTime.UtcNow;
            await db.SaveChangesAsync(cancellationToken);
        }
        return NoContent();
    }

    private static bool ValidPortions(List<PortionData>? portions) =>
        portions is null || (portions.All(x => x.PortionNumber is >= 1 and <= 8) &&
                             portions.Select(x => x.PortionNumber).Distinct().Count() == portions.Count);

    private static CaseVersion NewVersion(CaseRecord item, string changeType, string user) => new()
    {
        CaseId = item.CaseId,
        VersionNumber = item.CurrentVersion,
        ChangeType = changeType,
        SnapshotJson = JsonSerializer.Serialize(item),
        ChangedBy = user,
        ChangedAt = DateTime.UtcNow
    };

    private static void Apply(CaseRecord item, DraftData data)
    {
        item.CaseTitle = data.Title;
        item.RequestType = data.RequestType;
        item.WorkType = data.WorkType;
        item.Priority = data.Priority;
        item.RequestSource = data.RequestSource;
        item.DateReceived = data.DateReceived;
        item.RequestedBy = data.Assignee;
        item.CodeMode = data.CodeMode;
        item.CptHcpcsCode = data.Code;
        item.Descriptor = data.Descriptor;
        item.ParentheticalCptInstruction = data.Parenthetical;
        item.Manufacturer = data.Manufacturer;
        item.ProductName = data.Product;
        item.SiteOfService = data.SiteOfService;
        item.EffectiveDate = data.EffectiveDate;
        item.Jurisdiction = data.Jurisdiction;
        item.DueDate = data.DueDate;
        item.AssignedStaff = data.AssigneeTeam;
        item.Status = data.InitialStatus;
        item.Urgent = data.Urgent;
        item.ClinicalJudgment = data.Routing?.ClinicalJudgment;
        item.NovelTechnology = data.Routing?.NovelTechnology;
        item.MethodologyChanges = data.Routing?.MethodologyChanges;
        item.RoutingRationale = data.Routing?.Rationale;
        item.NotifyTeams = data.NotifyTeams;
        item.LockRouting = data.LockRouting;
        item.IssueSummary = data.IssueSummary;
        item.ComparatorCodes = data.ComparatorCodes;
        item.SpecialInstructions = data.SpecialInstructions;
        foreach (var portion in data.WorkPortions ?? [])
        {
            var existing = item.WorkPortions.FirstOrDefault(x => x.PortionNumber == portion.PortionNumber);
            if (existing is null)
            {
                existing = new CaseWorkPortion { CaseId = item.CaseId, PortionNumber = portion.PortionNumber };
                item.WorkPortions.Add(existing);
            }
            existing.AssignedTeam = portion.AssignedTeam;
            existing.AssignedStaff = portion.AssignedStaff;
            existing.DueDate = portion.DueDate;
        }
    }

    private static object ToResponse(CaseRecord item) => new
    {
        id = item.CaseId,
        item.CaseNumber,
        item.RowVersion,
        status = item.SubmissionStatus,
        attachments = item.Attachments.Where(x => !x.IsDeleted).Select(x => new { id = x.AttachmentId, name = x.OriginalFileName }),
        data = new DraftData
        {
            Title = item.CaseTitle, RequestType = item.RequestType, WorkType = item.WorkType,
            Priority = item.Priority, RequestSource = item.RequestSource, DateReceived = item.DateReceived,
            Assignee = item.RequestedBy, CodeMode = item.CodeMode, Code = item.CptHcpcsCode,
            Descriptor = item.Descriptor, Parenthetical = item.ParentheticalCptInstruction,
            Manufacturer = item.Manufacturer, Product = item.ProductName, SiteOfService = item.SiteOfService,
            EffectiveDate = item.EffectiveDate, Jurisdiction = item.Jurisdiction, DueDate = item.DueDate,
            AssigneeTeam = item.AssignedStaff, InitialStatus = item.Status, Urgent = item.Urgent,
            Routing = new RoutingData { ClinicalJudgment = item.ClinicalJudgment, NovelTechnology = item.NovelTechnology, MethodologyChanges = item.MethodologyChanges, Rationale = item.RoutingRationale },
            NotifyTeams = item.NotifyTeams, LockRouting = item.LockRouting, IssueSummary = item.IssueSummary,
            ComparatorCodes = item.ComparatorCodes, SpecialInstructions = item.SpecialInstructions,
            WorkPortions = item.WorkPortions.Select(x => new PortionData { PortionNumber = x.PortionNumber, AssignedTeam = x.AssignedTeam, AssignedStaff = x.AssignedStaff, DueDate = x.DueDate }).ToList()
        }
    };

    public sealed class DraftData
    {
        public string? Title { get; set; }
        public string? RequestType { get; set; }
        public string? WorkType { get; set; }
        public string? Priority { get; set; }
        public string? RequestSource { get; set; }
        public DateOnly? DateReceived { get; set; }
        public string? Assignee { get; set; }
        public string? CodeMode { get; set; }
        public string? Code { get; set; }
        public string? Descriptor { get; set; }
        public string? Parenthetical { get; set; }
        public string? Manufacturer { get; set; }
        public string? Product { get; set; }
        public string? SiteOfService { get; set; }
        public DateOnly? EffectiveDate { get; set; }
        public string? Jurisdiction { get; set; }
        public DateOnly? DueDate { get; set; }
        public string? AssigneeTeam { get; set; }
        public string? InitialStatus { get; set; }
        public bool? Urgent { get; set; }
        public RoutingData? Routing { get; set; }
        public bool? NotifyTeams { get; set; }
        public bool? LockRouting { get; set; }
        public string? IssueSummary { get; set; }
        public string? ComparatorCodes { get; set; }
        public string? SpecialInstructions { get; set; }
        public List<PortionData>? WorkPortions { get; set; }
        public byte[]? RowVersion { get; set; }
    }

    public sealed class RoutingData
    {
        public bool? ClinicalJudgment { get; set; }
        public bool? NovelTechnology { get; set; }
        public bool? MethodologyChanges { get; set; }
        public string? Rationale { get; set; }
    }

    public sealed class PortionData
    {
        public int PortionNumber { get; set; }
        public string? AssignedTeam { get; set; }
        public string? AssignedStaff { get; set; }
        public DateOnly? DueDate { get; set; }
    }
}
