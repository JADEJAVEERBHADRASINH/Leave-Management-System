using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LMS_Identity.Models;
using LMS_Identity.Data;

[Route("api/[controller]")]
[ApiController]
public class LMS_UsersController : ControllerBase
{
    private readonly IdentityDbContext _context;
    public LMS_UsersController(IdentityDbContext context)
    {
        _context = context;
    }

    // GET: api/LMS_Users
    [HttpGet]
    public async Task<ActionResult<IEnumerable<LMS_Users>>> GetLMS_Users()
    {
        return await _context.LMS_Users.ToListAsync();
    }

    // GET: api/LMS_Users/5
    [HttpGet("{userid}")]
    public async Task<ActionResult<LMS_Users>> GetLMS_Users(int userid)
    {
        var lms_users = await _context.LMS_Users.FindAsync(userid);

        if (lms_users == null)
        {
            return NotFound();
        }

        return lms_users;
    }

    // PUT: api/LMS_Users/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{userid}")]
    public async Task<IActionResult> PutLMS_Users(int? userid, LMS_Users lms_users)
    {
        if (userid != lms_users.UserId)
        {
            return BadRequest();
        }

        _context.Entry(lms_users).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!LMS_UsersExists(userid))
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

    // POST: api/LMS_Users
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<LMS_Users>> PostLMS_Users(LMS_Users lms_users)
    {
        _context.LMS_Users.Add(lms_users);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetLMS_Users", new { userid = lms_users.UserId }, lms_users);
    }

    // DELETE: api/LMS_Users/5
    [HttpDelete("{userid}")]
    public async Task<IActionResult> DeleteLMS_Users(int? userid)
    {
        var lms_users = await _context.LMS_Users.FindAsync(userid);
        if (lms_users == null)
        {
            return NotFound();
        }

        _context.LMS_Users.Remove(lms_users);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool LMS_UsersExists(int? userid)
    {
        return _context.LMS_Users.Any(e => e.UserId == userid);
    }
}
