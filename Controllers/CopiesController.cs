using BibliotekaAPI.Data;
using BibliotekaAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Route("copies")]
[ApiController]
public class CopiesController : ControllerBase
{
    private readonly AppDbContext _context;
    public CopiesController(AppDbContext context) => _context = context;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Copy>>> GetCopies() => await _context.Copies.Include(c => c.book).ToListAsync();

    [HttpPost]
    public async Task<ActionResult<Copy>> PostCopy(Copy copy)
    {
        _context.Copies.Add(copy);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetCopies), new { id = copy.id }, copy);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCopy(int id)
    {
        var copy = await _context.Copies.FindAsync(id);
        if (copy == null) return NotFound();
        _context.Copies.Remove(copy);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}