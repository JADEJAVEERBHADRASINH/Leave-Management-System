using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LMS_Leave_Configuration.Models;
using LMS_Leave_Configuration.Data;

[Route("api/[controller]")]
[ApiController]
public class LMS_CalenderYearsController : ControllerBase
{
    private readonly ConfigrationDbContext _context;
    public LMS_CalenderYearsController(ConfigrationDbContext context)
    {
        _context = context;
    }

    // GET: api/LMS_CalenderYears
    [HttpGet]
    public async Task<ActionResult<IEnumerable<LMS_CalenderYears>>> GetLMS_CalenderYears()
    {
        return await _context.LMS_CalenderYears.ToListAsync();
    }

    // GET: api/LMS_CalenderYears/5
    [HttpGet("{calendaryearid}")]
    public async Task<ActionResult<LMS_CalenderYears>> GetLMS_CalenderYears(int calendaryearid)
    {
        var lms_calenderyears = await _context.LMS_CalenderYears.FindAsync(calendaryearid);

        if (lms_calenderyears == null)
        {
            return NotFound();
        }

        return lms_calenderyears;
    }

    // PUT: api/LMS_CalenderYears/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{calendaryearid}")]
    public async Task<IActionResult> PutLMS_CalenderYears(int? calendaryearid, LMS_CalenderYears lms_calenderyears)
    {
        if (calendaryearid != lms_calenderyears.CalendarYearId)
        {
            return BadRequest();
        }

        _context.Entry(lms_calenderyears).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!LMS_CalenderYearsExists(calendaryearid))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    // POST: api/LMS_CalenderYears
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<LMS_CalenderYears>> PostLMS_CalenderYears(LMS_CalenderYears lms_calenderyears)
    {
        _context.LMS_CalenderYears.Add(lms_calenderyears);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetLMS_CalenderYears", new { calendaryearid = lms_calenderyears.CalendarYearId }, lms_calenderyears);
    }

    // DELETE: api/LMS_CalenderYears/5
    [HttpDelete("{calendaryearid}")]
    public async Task<IActionResult> DeleteLMS_CalenderYears(int? calendaryearid)
    {
        var lms_calenderyears = await _context.LMS_CalenderYears.FindAsync(calendaryearid);
        if (lms_calenderyears == null)
        {
            return NotFound();
        }

        _context.LMS_CalenderYears.Remove(lms_calenderyears);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool LMS_CalenderYearsExists(int? calendaryearid)
    {
        return _context.LMS_CalenderYears.Any(e => e.CalendarYearId == calendaryearid);
    }
}
