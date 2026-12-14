using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MPAAPI.Data;
using MPAAPI.Models;

namespace MPAAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AttachmentsController(AppDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Attachment>>> GetAll(CancellationToken cancellationToken)
    {
        var items = await dbContext.Attachments.AsNoTracking().ToListAsync(cancellationToken);
        return Ok(items);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Attachment>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var item = await dbContext.Attachments.AsNoTracking().FirstOrDefaultAsync(x => x.AttachmentId == id, cancellationToken);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<Attachment>> Create(Attachment model, CancellationToken cancellationToken)
    {
        if (model.AttachmentId == Guid.Empty)
        {
            model.AttachmentId = Guid.NewGuid();
        }

        dbContext.Attachments.Add(model);
        await dbContext.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = model.AttachmentId }, model);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, Attachment model, CancellationToken cancellationToken)
    {
        if (id != model.AttachmentId)
        {
            return BadRequest("Route id and payload AttachmentId must match.");
        }

        var exists = await dbContext.Attachments.AnyAsync(x => x.AttachmentId == id, cancellationToken);
        if (!exists)
        {
            return NotFound();
        }

        dbContext.Entry(model).State = EntityState.Modified;
        await dbContext.SaveChangesAsync(cancellationToken);

        return NoContent();
    }
}