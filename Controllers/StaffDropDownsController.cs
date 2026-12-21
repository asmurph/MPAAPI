using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MPAAPI.Data;
using MPAAPI.Models;

namespace MPAAPI.Controllers

{
    [ApiController]
    [Route("api/[controller]")]
    public class StaffDropDownsController(AppDbContext dbContext) : ControllerBase

    {
        // Existing dropdown endpoints
        [HttpGet("cmd-research-analysts")]
        public Task<IActionResult> GetCMDResearchAnalysts(CancellationToken ct) => GetAll("cmd-research-analysts", ct);

        [HttpGet("cmds-staff")]
        public Task<IActionResult> GetCMDsStaff(CancellationToken ct) => GetAll("cmds-staff", ct);

        [HttpGet("medical-policy-specialists")]
        public Task<IActionResult> GetMedicalPolicySpecialists(CancellationToken ct) => GetAll("medical-policy-specialists", ct);

            GetAll("medical-policy-specialists", ct);

        [HttpGet("medical-research-consultants")]
        public Task<IActionResult> GetMedicalResearchConsultants(CancellationToken ct) => GetAll("medical-research-consultants", ct);   

        public Task<IActionResult> GetMedicalResearchConsultants( CancellationToken ct) => GetAll("medical-research-consultants", ct);

        [HttpGet("nurses-staff")]
        public Task<IActionResult> GetNursesStaff(CancellationToken ct) => GetAll("nurses-staff", ct);

        [HttpGet("pricing-staff")]
        public Task<IActionResult> GetPricingStaff(CancellationToken ct) => GetAll("pricing-staff", ct);            

        [HttpGet("business-analysts")]
        public Task<IActionResult> GetBusinessAnalysts(CancellationToken ct) => GetAll("business-analysts", ct);

        // Generic CRUD endpoints

        [HttpGet("{category}/{id:int}")]
        public async Task<IActionResult> GetById(string category, int id, CancellationToken ct)
        {
            var set = GetSet(category);
            if (set == null) return NotFound("Unknown staff category.");
            var staff = await set.FindAsync(new object[] { id }, ct);
            return staff == null ? NotFound() : Ok(staff);
        }

        [HttpPost("{category}")]
        public async Task<IActionResult> Create(string category,[FromBody] StaffRequest request,CancellationToken ct)
        {

            var set = GetSet(category);

            if (set == null) return NotFound("Unknown staff category.");

            if (string.IsNullOrWhiteSpace(request.StaffName))

                return BadRequest("StaffName is required.");

            var entity = CreateEntity(category, request);

            if (entity == null) return NotFound();

            dbContext.Add(entity);

            await dbContext.SaveChangesAsync(ct);

            var id = (int)dbContext.Entry(entity)

                .Property("StaffId").CurrentValue!;

            return CreatedAtAction(

                nameof(GetById),

                new { category, id },

                entity);

        }

        [HttpPut("{category}/{id:int}")]

        public async Task<IActionResult> Update(

            string category,

            int id,

            [FromBody] StaffRequest request,

            CancellationToken ct)

        {

            var set = GetSet(category);

            if (set == null) return NotFound("Unknown staff category.");

            if (string.IsNullOrWhiteSpace(request.StaffName))

                return BadRequest("StaffName is required.");

            var entity = await set.FindAsync(

                new object[] { id }, ct);

            if (entity == null) return NotFound();

            dbContext.Entry(entity)

                .Property("StaffName")

                .CurrentValue = request.StaffName.Trim();

            if (category.Equals(

                "pricing-staff",

                StringComparison.OrdinalIgnoreCase))

            {

                dbContext.Entry(entity)

                    .Property("JobTitle")

                    .CurrentValue = request.JobTitle;

            }

            await dbContext.SaveChangesAsync(ct);

            return Ok(entity);

        }

        [HttpDelete("{category}/{id:int}")]

        public async Task<IActionResult> Delete(

            string category, int id, CancellationToken ct)

        {

            var set = GetSet(category);

            if (set == null) return NotFound("Unknown staff category.");

            var entity = await set.FindAsync(

                new object[] { id }, ct);

            if (entity == null) return NotFound();

            dbContext.Remove(entity);

            await dbContext.SaveChangesAsync(ct);

            return NoContent();

        }

        private async Task<IActionResult> GetAll(

            string category, CancellationToken ct)

        {

            var set = GetSet(category);

            if (set == null) return NotFound();

            var items = await set.AsNoTracking().ToListAsync(ct);

            return Ok(items);

        }

        private IQueryable<object>? GetSet(string category) =>

            category.ToLowerInvariant() switch

            {

                "cmd-research-analysts" =>

                    dbContext.CMDResearchAnalystStaff,

                "cmds-staff" =>

                    dbContext.CMDsStaff,

                "medical-policy-specialists" =>

                    dbContext.MedicalPolicySpecialists,

                "medical-research-consultants" =>

                    dbContext.MedicalResearchConsultants,

                "nurses-staff" =>

                    dbContext.NursesStaff,

                "pricing-staff" =>

                    dbContext.PricingStaff,

                "business-analysts" =>

                    dbContext.Set<BusinessAnalyst>(),

                _ => null

            };

        private object? CreateEntity(

            string category, StaffRequest request) =>

            category.ToLowerInvariant() switch

            {

                "cmd-research-analysts" =>

                    new CMDResearchAnalystStaff

                    {

                        StaffName = request.StaffName.Trim()

                    },

                "cmds-staff" =>

                    new CMDsStaff

                    {

                        StaffName = request.StaffName.Trim()

                    },

                "medical-policy-specialists" =>

                    new MedicalPolicySpecialist

                    {

                        StaffName = request.StaffName.Trim()

                    },

                "medical-research-consultants" =>

                    new MedicalResearchConsultant

                    {

                        StaffName = request.StaffName.Trim()

                    },

                "nurses-staff" =>

                    new NursesStaff

                    {

                        StaffName = request.StaffName.Trim()

                    },

                "pricing-staff" =>

                    new PricingStaff

                    {

                        StaffName = request.StaffName.Trim(),

                        JobTitle = request.JobTitle

                    },

                "business-analysts" =>

                    new BusinessAnalyst

                    {

                        StaffName = request.StaffName.Trim()

                    },

                _ => null

            };

    }

    public class StaffRequest

    {

        public string StaffName { get; set; } = string.Empty;

        public string? JobTitle { get; set; }

    }

}