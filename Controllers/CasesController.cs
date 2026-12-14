using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MPAAPI.Data;
using MPAAPI.Models;
using Microsoft.AspNetCore.Authorization;

namespace MPAAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class CasesController(AppDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CaseRecord>>> GetAll(CancellationToken cancellationToken)
    {
        var items = await dbContext.Cases.AsNoTracking().ToListAsync(cancellationToken);
        return Ok(items);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<CaseRecord>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var item = await dbContext.Cases.AsNoTracking().FirstOrDefaultAsync(x => x.CaseId == id, cancellationToken);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<CaseRecord>> Create(CaseRecord model, CancellationToken cancellationToken)
    {
        var currentUser = User.Identity?.Name ?? "UnknownUser";

        if (model.CaseId == Guid.Empty)
        {
            model.CaseId = Guid.NewGuid();
        }

        model.CreatedAt = model.CreatedAt == default ? DateTime.UtcNow : model.CreatedAt;
        model.CreatedBy = string.IsNullOrWhiteSpace(model.CreatedBy) ? currentUser : model.CreatedBy;
        model.SubmissionStatus = model.SubmissionStatus is "Completed" ? "Completed" : "Draft";

        if (model.SubmissionStatus == "Completed")
        {
            model.SubmittedAt = DateTime.UtcNow;
            model.SubmittedBy = currentUser;
        }

        dbContext.Cases.Add(model);
        await dbContext.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = model.CaseId }, model);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, CaseRecord model, CancellationToken cancellationToken)
    {
        if (id != model.CaseId)
        {
            return BadRequest("Route id and payload CaseId must match.");
        }

        var exists = await dbContext.Cases.AnyAsync(x => x.CaseId == id, cancellationToken);
        if (!exists)
        {
            return NotFound();
        }

        dbContext.Entry(model).State = EntityState.Modified;
        await dbContext.SaveChangesAsync(cancellationToken);

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var item = await dbContext.Cases.FirstOrDefaultAsync(x => x.CaseId == id, cancellationToken);
        if (item is null)
        {
            return NotFound();
        }

        dbContext.Cases.Remove(item);
        await dbContext.SaveChangesAsync(cancellationToken);

        return NoContent();
    }

    [HttpPost("{id:guid}/submit/draft")]
    public Task<IActionResult> SubmitDraft(Guid id, SubmitCaseRequest request, CancellationToken cancellationToken)
    {
        return UpdateSubmissionStatus(id, "Draft", request.Notes, cancellationToken);
    }

    [HttpPost("{id:guid}/submit/completed")]
    public Task<IActionResult> SubmitCompleted(Guid id, SubmitCaseRequest request, CancellationToken cancellationToken)
    {
        return UpdateSubmissionStatus(id, "Completed", request.Notes, cancellationToken);
    }

    private async Task<IActionResult> UpdateSubmissionStatus(
        Guid id,
        string targetStatus,
        string? notes,
        CancellationToken cancellationToken)
    {
        var item = await dbContext.Cases.FirstOrDefaultAsync(x => x.CaseId == id, cancellationToken);
        if (item is null)
        {
            return NotFound();
        }

        var currentUser = User.Identity?.Name ?? "UnknownUser";
        var fromStatus = item.SubmissionStatus;

        item.SubmissionStatus = targetStatus;
        item.UpdatedAt = DateTime.UtcNow;
        item.UpdatedBy = currentUser;

        if (targetStatus == "Completed")
        {
            item.SubmittedAt = DateTime.UtcNow;
            item.SubmittedBy = currentUser;
        }
        else
        {
            item.SubmittedAt = null;
            item.SubmittedBy = null;
        }

        dbContext.CaseSubmissionHistory.Add(new CaseSubmissionHistory
        {
            CaseId = item.CaseId,
            FromStatus = fromStatus,
            ToStatus = targetStatus,
            CaseVersionNumber = item.CurrentVersion,
            PerformedBy = currentUser,
            PerformedAt = DateTime.UtcNow,
            Notes = notes
        });

        await dbContext.SaveChangesAsync(cancellationToken);
        return Ok(item);
    }

    public sealed record SubmitCaseRequest(string? Notes);
}
