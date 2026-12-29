using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LMS_Identity.Models;
using LMS_Identity.Data;

[Route("api/[controller]")]
[ApiController]
public class LMS_RefreshTokensController : ControllerBase
{
    private readonly IdentityDbContext _context;
    public LMS_RefreshTokensController(IdentityDbContext context)
    {
        _context = context;
    }

    // GET: api/LMS_RefreshTokens
    [HttpGet]
    public async Task<ActionResult<IEnumerable<LMS_RefreshTokens>>> GetLMS_RefreshTokens()
    {
        return await _context.LMS_RefreshTokens.ToListAsync();
    }

    // GET: api/LMS_RefreshTokens/5
    [HttpGet("{refreshtokenid}")]
    public async Task<ActionResult<LMS_RefreshTokens>> GetLMS_RefreshTokens(int refreshtokenid)
    {
        var lms_refreshtokens = await _context.LMS_RefreshTokens.FindAsync(refreshtokenid);

        if (lms_refreshtokens == null)
        {
            return NotFound();
        }

        return lms_refreshtokens;
    }

    // PUT: api/LMS_RefreshTokens/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{refreshtokenid}")]
    public async Task<IActionResult> PutLMS_RefreshTokens(int? refreshtokenid, LMS_RefreshTokens lms_refreshtokens)
    {
        if (refreshtokenid != lms_refreshtokens.RefreshTokenId)
        {
            return BadRequest();
        }

        _context.Entry(lms_refreshtokens).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!LMS_RefreshTokensExists(refreshtokenid))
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

    // POST: api/LMS_RefreshTokens
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<LMS_RefreshTokens>> PostLMS_RefreshTokens(LMS_RefreshTokens lms_refreshtokens)
    {
        _context.LMS_RefreshTokens.Add(lms_refreshtokens);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetLMS_RefreshTokens", new { refreshtokenid = lms_refreshtokens.RefreshTokenId }, lms_refreshtokens);
    }

    // DELETE: api/LMS_RefreshTokens/5
    [HttpDelete("{refreshtokenid}")]
    public async Task<IActionResult> DeleteLMS_RefreshTokens(int? refreshtokenid)
    {
        var lms_refreshtokens = await _context.LMS_RefreshTokens.FindAsync(refreshtokenid);
        if (lms_refreshtokens == null)
        {
            return NotFound();
        }

        _context.LMS_RefreshTokens.Remove(lms_refreshtokens);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool LMS_RefreshTokensExists(int? refreshtokenid)
    {
        return _context.LMS_RefreshTokens.Any(e => e.RefreshTokenId == refreshtokenid);
    }
}
