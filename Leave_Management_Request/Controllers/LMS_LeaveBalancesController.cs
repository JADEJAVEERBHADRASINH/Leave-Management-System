using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LMS_LeaveRequest_Management.Models;
using LMS_LeaveRequest_Management.Data;

[Route("api/[controller]")]
[ApiController]
public class LMS_LeaveBalancesController : ControllerBase
{
    private readonly RequestDbContext _context;
    public LMS_LeaveBalancesController(RequestDbContext context)
    {
        _context = context;
    }

    // GET: api/LMS_LeaveBalances
    [HttpGet]
    public async Task<ActionResult<IEnumerable<LMS_LeaveBalances>>> GetLMS_LeaveBalances()
    {
        return await _context.LMS_LeaveBalances.ToListAsync();
    }

    // GET: api/LMS_LeaveBalances/5
    [HttpGet("{balanceid}")]
    public async Task<ActionResult<LMS_LeaveBalances>> GetLMS_LeaveBalances(int balanceid)
    {
        var lms_leavebalances = await _context.LMS_LeaveBalances.FindAsync(balanceid);

        if (lms_leavebalances == null)
        {
            return NotFound();
        }

        return lms_leavebalances;
    }

    // PUT: api/LMS_LeaveBalances/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{balanceid}")]
    public async Task<IActionResult> PutLMS_LeaveBalances(int? balanceid, LMS_LeaveBalances lms_leavebalances)
    {
        if (balanceid != lms_leavebalances.BalanceId)
        {
            return BadRequest();
        }

        _context.Entry(lms_leavebalances).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!LMS_LeaveBalancesExists(balanceid))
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

    // POST: api/LMS_LeaveBalances
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<LMS_LeaveBalances>> PostLMS_LeaveBalances(LMS_LeaveBalances lms_leavebalances)
    {
        _context.LMS_LeaveBalances.Add(lms_leavebalances);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetLMS_LeaveBalances", new { balanceid = lms_leavebalances.BalanceId }, lms_leavebalances);
    }

    // DELETE: api/LMS_LeaveBalances/5
    [HttpDelete("{balanceid}")]
    public async Task<IActionResult> DeleteLMS_LeaveBalances(int? balanceid)
    {
        var lms_leavebalances = await _context.LMS_LeaveBalances.FindAsync(balanceid);
        if (lms_leavebalances == null)
        {
            return NotFound();
        }

        _context.LMS_LeaveBalances.Remove(lms_leavebalances);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool LMS_LeaveBalancesExists(int? balanceid)
    {
        return _context.LMS_LeaveBalances.Any(e => e.BalanceId == balanceid);
    }
}
