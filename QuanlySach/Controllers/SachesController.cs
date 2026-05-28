using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanlySach.Models;

[Route("api/[controller]")]
[ApiController]
public class SachesController : ControllerBase
{
    private readonly SachDbContext _context;
    public SachesController(SachDbContext context)
    {
        _context = context;
    }

    // GET: api/Sach
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Sach>>> GetSach()
    {
        return await _context.Sachs.ToListAsync();
    }

    // GET: api/Sach/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Sach>> GetSach(int id)
    {
        var sach = await _context.Sachs.FindAsync(id);

        if (sach == null)
        {
            return NotFound();
        }

        return sach;
    }

    // PUT: api/Sach/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutSach(int? id, Sach sach)
    {
        if (id != sach.Id)
        {
            return BadRequest();
        }

        _context.Entry(sach).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!SachExists(id))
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

    // POST: api/Sach
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Sach>> PostSach(Sach sach)
    {
        _context.Sachs.Add(sach);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetSach", new { id = sach.Id }, sach);
    }

    // DELETE: api/Sach/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteSach(int? id)
    {
        var sach = await _context.Sachs.FindAsync(id);
        if (sach == null)
        {
            return NotFound();
        }

        _context.Sachs.Remove(sach);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool SachExists(int? id)
    {
        return _context.Sachs.Any(e => e.Id == id);
    }
}
