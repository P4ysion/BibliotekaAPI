using BibliotekaAPI.Data;
using BibliotekaAPI.Models;
using BibliotekaAPI.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BibliotekaAPI.Controllers
{
    [Route("books")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly AppDbContext _context;
        public BooksController(AppDbContext context) => _context = context;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Book>>> GetBooks([FromQuery] int? authorId)
        {
            var query = _context.Books.Include(b => b.author).AsQueryable();
            if (authorId.HasValue) query = query.Where(b => b.authorId == authorId.Value);
            return await query.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Book>> GetBook(long id) 
        {
            var book = await _context.Books.Include(b => b.author).FirstOrDefaultAsync(b => b.id == (int)id);
            if (book == null) return NotFound();
            return book;
        }

        [HttpPost]
        public async Task<ActionResult<Book>> PostBook(BookCreateDto dto)
        {
            if (string.IsNullOrEmpty(dto.title) || dto.year < 0) return BadRequest();

            var authorExists = await _context.Authors.AnyAsync(a => a.id == dto.authorId);
            if (!authorExists) return BadRequest();

            var book = new Book { title = dto.title, year = dto.year, authorId = dto.authorId };
            _context.Books.Add(book);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetBook), new { id = book.id },
                await _context.Books.Include(b => b.author).FirstAsync(b => b.id == book.id));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutBook(long id, BookCreateDto dto) 
        {
            if (string.IsNullOrEmpty(dto.title) || dto.year < 0) return BadRequest();

            var book = await _context.Books.FindAsync((int)id);
            if (book == null) return NotFound(); 

            var authorExists = await _context.Authors.AnyAsync(a => a.id == dto.authorId);
            if (!authorExists) return BadRequest();

            book.title = dto.title;
            book.year = dto.year;
            book.authorId = dto.authorId;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(long id) 
        {
            var book = await _context.Books.FindAsync((int)id);
            if (book == null) return NotFound();
            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}