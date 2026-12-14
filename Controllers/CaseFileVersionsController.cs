using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MPAAPI.Data;
using MPAAPI.Models;

namespace MPAAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class CaseFileVersionsController(AppDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CaseFileVersion>>> GetAll(CancellationToken cancellationToken)
    {
        var items = await dbContext.CaseFileVersions.AsNoTracking().ToListAsync(cancellationToken);
        return Ok(items);
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<CaseFileVersion>> GetById(long id, CancellationToken cancellationToken)
    {
        var item = await dbContext.CaseFileVersions.AsNoTracking().FirstOrDefaultAsync(x => x.CaseFileVersionId == id, cancellationToken);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<CaseFileVersion>> Create(CaseFileVersion model, CancellationToken cancellationToken)
    {
        dbContext.CaseFileVersions.Add(model);
        await dbContext.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = model.CaseFileVersionId }, model);
    }
}