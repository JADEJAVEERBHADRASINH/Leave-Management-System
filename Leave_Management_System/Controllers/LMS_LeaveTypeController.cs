using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LMS_Leave_Configuration.Models;
using LMS_Leave_Configuration.Data;

[Route("api/[controller]")]
[ApiController]
public class LMS_LeaveTypeController : ControllerBase
{
    private readonly ConfigrationDbContext _context;
    public LMS_LeaveTypeController(ConfigrationDbContext context)
    {
        _context = context;
    }

    // GET: api/LMS_LeaveType
    [HttpGet]
    public async Task<ActionResult<IEnumerable<LMS_LeaveType>>> GetLMS_LeaveType()
    {
        return await _context.LMS_LeaveType.ToListAsync();
    }

    // GET: api/LMS_LeaveType/5
    [HttpGet("{leavetypeid}")]
    public async Task<ActionResult<LMS_LeaveType>> GetLMS_LeaveType(int leavetypeid)
    {
        var lms_leavetype = await _context.LMS_LeaveType.FindAsync(leavetypeid);

        if (lms_leavetype == null)
        {
            return NotFound();
        }

        return lms_leavetype;
    }

    // PUT: api/LMS_LeaveType/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{leavetypeid}")]
    public async Task<IActionResult> PutLMS_LeaveType(int? leavetypeid, LMS_LeaveType lms_leavetype)
    {
        if (leavetypeid != lms_leavetype.LeaveTypeId)
        {
            return BadRequest();
        }

        _context.Entry(lms_leavetype).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!LMS_LeaveTypeExists(leavetypeid))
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

    // POST: api/LMS_LeaveType
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<LMS_LeaveType>> PostLMS_LeaveType(LMS_LeaveType lms_leavetype)
    {
        _context.LMS_LeaveType.Add(lms_leavetype);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetLMS_LeaveType", new { leavetypeid = lms_leavetype.LeaveTypeId }, lms_leavetype);
    }

    // DELETE: api/LMS_LeaveType/5
    [HttpDelete("{leavetypeid}")]
    public async Task<IActionResult> DeleteLMS_LeaveType(int? leavetypeid)
    {
        var lms_leavetype = await _context.LMS_LeaveType.FindAsync(leavetypeid);
        if (lms_leavetype == null)
        {
            return NotFound();
        }

        _context.LMS_LeaveType.Remove(lms_leavetype);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool LMS_LeaveTypeExists(int? leavetypeid)
    {
        return _context.LMS_LeaveType.Any(e => e.LeaveTypeId == leavetypeid);
    }
}
