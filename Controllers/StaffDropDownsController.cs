using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MPAAPI.Data;
using MPAAPI.Models;

namespace MPAAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class StaffDropDownsController(AppDbContext dbContext) : ControllerBase
{
    [HttpGet("cmd-research-analysts")]
    public Task<IActionResult> GetCMDResearchAnalysts(CancellationToken cancellationToken)
        => GetAll("cmd-research-analysts", cancellationToken);

    [HttpGet("cmds-staff")]
    public Task<IActionResult> GetCMDsStaff(CancellationToken cancellationToken)
        => GetAll("cmds-staff", cancellationToken);

    [HttpGet("medical-policy-specialists")]
    public Task<IActionResult> GetMedicalPolicySpecialists(CancellationToken cancellationToken)
        => GetAll("medical-policy-specialists", cancellationToken);

    [HttpGet("medical-research-consultants")]
    public Task<IActionResult> GetMedicalResearchConsultants(CancellationToken cancellationToken)
        => GetAll("medical-research-consultants", cancellationToken);

    [HttpGet("nurses-staff")]
    public Task<IActionResult> GetNursesStaff(CancellationToken cancellationToken)
        => GetAll("nurses-staff", cancellationToken);

    [HttpGet("pricing-staff")]
    public Task<IActionResult> GetPricingStaff(CancellationToken cancellationToken)
        => GetAll("pricing-staff", cancellationToken);

    [HttpGet("business-analysts")]
    public Task<IActionResult> GetBusinessAnalysts(CancellationToken cancellationToken)
        => GetAll("business-analysts", cancellationToken);

    [HttpGet("{category}/{id:int}")]
    public async Task<IActionResult> GetById(string category, int id, CancellationToken cancellationToken)
    {
        var set = GetSet(category);
        if (set is null)
        {
            return NotFound("Unknown staff category.");
        }

        var staff = await set.AsNoTracking()
            .FirstOrDefaultAsync(entity => EF.Property<int>(entity, "StaffId") == id, cancellationToken);

        return staff is null ? NotFound() : Ok(staff);
    }

    [HttpPost("{category}")]
    public async Task<IActionResult> Create(
        string category,
        [FromBody] StaffRequest request,
        CancellationToken cancellationToken)
    {
        var set = GetSet(category);
        if (set is null)
        {
            return NotFound("Unknown staff category.");
        }

        var staffName = request.GetStaffName();
        if (string.IsNullOrWhiteSpace(staffName))
        {
            return BadRequest("Staff name is required.");
        }

        var entity = CreateEntity(category, staffName);
        if (entity is null)
        {
            return NotFound("Unknown staff category.");
        }

        dbContext.Add(entity);
        await dbContext.SaveChangesAsync(cancellationToken);

        var id = (int)dbContext.Entry(entity).Property("StaffId").CurrentValue!;
        return CreatedAtAction(nameof(GetById), new { category, id }, entity);
    }

    [HttpPut("{category}/{id:int}")]
    public async Task<IActionResult> Update(
        string category,
        int id,
        [FromBody] StaffRequest request,
        CancellationToken cancellationToken)
    {
        var set = GetSet(category);
        if (set is null)
        {
            return NotFound("Unknown staff category.");
        }

        var staffName = request.GetStaffName();
        if (string.IsNullOrWhiteSpace(staffName))
        {
            return BadRequest("Staff name is required.");
        }

        var entity = await set.FirstOrDefaultAsync(
            item => EF.Property<int>(item, "StaffId") == id,
            cancellationToken);

        if (entity is null)
        {
            return NotFound();
        }

        dbContext.Entry(entity).Property("StaffName").CurrentValue = staffName.Trim();
        await dbContext.SaveChangesAsync(cancellationToken);

        return Ok(entity);
    }

    [HttpDelete("{category}/{id:int}")]
    public async Task<IActionResult> Delete(string category, int id, CancellationToken cancellationToken)
    {
        var set = GetSet(category);
        if (set is null)
        {
            return NotFound("Unknown staff category.");
        }

        var entity = await set.FirstOrDefaultAsync(
            item => EF.Property<int>(item, "StaffId") == id,
            cancellationToken);

        if (entity is null)
        {
            return NotFound();
        }

        dbContext.Remove(entity);
        await dbContext.SaveChangesAsync(cancellationToken);

        return NoContent();
    }

    private async Task<IActionResult> GetAll(string category, CancellationToken cancellationToken)
    {
        var set = GetSet(category);
        if (set is null)
        {
            return NotFound("Unknown staff category.");
        }

        var items = await set.AsNoTracking().ToListAsync(cancellationToken);
        return Ok(items);
    }

    private IQueryable<object>? GetSet(string category) =>
        category.ToLowerInvariant() switch
        {
            "cmd-research-analysts" => dbContext.CMDResearchAnalystStaff.Cast<object>(),
            "cmds-staff" => dbContext.CMDsStaff.Cast<object>(),
            "medical-policy-specialists" => dbContext.MedicalPolicySpecialists.Cast<object>(),
            "medical-research-consultants" => dbContext.MedicalResearchConsultants.Cast<object>(),
            "nurses-staff" => dbContext.NursesStaff.Cast<object>(),
            "pricing-staff" => dbContext.PricingStaff.Cast<object>(),
            "business-analysts" => dbContext.BusinessAnalysts.Cast<object>(),
            _ => null
        };

    private static object? CreateEntity(string category, string staffName) =>
        category.ToLowerInvariant() switch
        {
            "cmd-research-analysts" => new CMDResearchAnalystStaff { StaffName = staffName.Trim() },
            "cmds-staff" => new CMDsStaff { StaffName = staffName.Trim() },
            "medical-policy-specialists" => new MedicalPolicySpecialist { StaffName = staffName.Trim() },
            "medical-research-consultants" => new MedicalResearchConsultant { StaffName = staffName.Trim() },
            "nurses-staff" => new NursesStaff { StaffName = staffName.Trim() },
            "pricing-staff" => new PricingStaff { StaffName = staffName.Trim() },
            "business-analysts" => new BusinessAnalyst { StaffName = staffName.Trim() },
            _ => null
        };

    public sealed record StaffRequest
    {
        public string? StaffName { get; init; }

        public string? StaName { get; init; }

        internal string? GetStaffName() =>
            !string.IsNullOrWhiteSpace(StaName) ? StaName : StaffName;
    }
}