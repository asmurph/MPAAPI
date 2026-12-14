using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MPAAPI.Data;
using MPAAPI.Models;

namespace MPAAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class CaseSubmissionHistoryController(AppDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CaseSubmissionHistory>>> GetAll(CancellationToken cancellationToken)
    {
        var items = await dbContext.CaseSubmissionHistory.AsNoTracking().ToListAsync(cancellationToken);
        return Ok(items);
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<CaseSubmissionHistory>> GetById(long id, CancellationToken cancellationToken)
    {
        var item = await dbContext.CaseSubmissionHistory.AsNoTracking().FirstOrDefaultAsync(x => x.SubmissionEventId == id, cancellationToken);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<CaseSubmissionHistory>> Create(CaseSubmissionHistory model, CancellationToken cancellationToken)
    {
        dbContext.CaseSubmissionHistory.Add(model);
        await dbContext.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = model.SubmissionEventId }, model);
    }
}