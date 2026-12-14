using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MPAAPI.Data;
using MPAAPI.Models;

namespace MPAAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class CasesVersionsController(AppDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CaseVersion>>> GetAll(CancellationToken cancellationToken)
    {
        var items = await dbContext.CasesVersions.AsNoTracking().ToListAsync(cancellationToken);
        return Ok(items);
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<CaseVersion>> GetById(long id, CancellationToken cancellationToken)
    {
        var item = await dbContext.CasesVersions.AsNoTracking().FirstOrDefaultAsync(x => x.CaseVersionId == id, cancellationToken);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<CaseVersion>> Create(CaseVersion model, CancellationToken cancellationToken)
    {
        dbContext.CasesVersions.Add(model);
        await dbContext.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = model.CaseVersionId }, model);
    }
}