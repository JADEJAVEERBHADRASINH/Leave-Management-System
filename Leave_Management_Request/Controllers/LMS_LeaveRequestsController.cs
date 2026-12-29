using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LMS_LeaveRequest_Management.Models;
using LMS_LeaveRequest_Management.Data;

[Route("api/[controller]")]
[ApiController]
public class LMS_LeaveRequestsController : ControllerBase
{
    private readonly RequestDbContext _context;
    public LMS_LeaveRequestsController(RequestDbContext context)
    {
        _context = context;
    }

    // GET: api/LMS_LeaveRequests
    [HttpGet]
    public async Task<ActionResult<IEnumerable<LMS_LeaveRequests>>> GetLMS_LeaveRequests()
    {
        return await _context.LMS_LeaveRequests.ToListAsync();
    }

    // GET: api/LMS_LeaveRequests/5
    [HttpGet("{requestid}")]
    public async Task<ActionResult<LMS_LeaveRequests>> GetLMS_LeaveRequests(int requestid)
    {
        var lms_leaverequests = await _context.LMS_LeaveRequests.FindAsync(requestid);

        if (lms_leaverequests == null)
        {
            return NotFound();
        }

        return lms_leaverequests;
    }

    // PUT: api/LMS_LeaveRequests/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{requestid}")]
    public async Task<IActionResult> PutLMS_LeaveRequests(int? requestid, LMS_LeaveRequests lms_leaverequests)
    {
        if (requestid != lms_leaverequests.RequestId)
        {
            return BadRequest();
        }

        _context.Entry(lms_leaverequests).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!LMS_LeaveRequestsExists(requestid))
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

    // POST: api/LMS_LeaveRequests
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<LMS_LeaveRequests>> PostLMS_LeaveRequests(LMS_LeaveRequests lms_leaverequests)
    {
        _context.LMS_LeaveRequests.Add(lms_leaverequests);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetLMS_LeaveRequests", new { requestid = lms_leaverequests.RequestId }, lms_leaverequests);
    }

    // DELETE: api/LMS_LeaveRequests/5
    [HttpDelete("{requestid}")]
    public async Task<IActionResult> DeleteLMS_LeaveRequests(int? requestid)
    {
        var lms_leaverequests = await _context.LMS_LeaveRequests.FindAsync(requestid);
        if (lms_leaverequests == null)
        {
            return NotFound();
        }

        _context.LMS_LeaveRequests.Remove(lms_leaverequests);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool LMS_LeaveRequestsExists(int? requestid)
    {
        return _context.LMS_LeaveRequests.Any(e => e.RequestId == requestid);
    }
}
