using LibraryApiProject.Data;
using LibraryApiProject.Models;
using LibraryApiProject.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryApiProject.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly LibraryDbContext _context;
        public BooksController(LibraryDbContext context) { _context = context; }

        [HttpPost]
        public async Task<ActionResult<Book>> PostBook(BookDto bookDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var book = new Book { Title = bookDto.Title, Author = bookDto.Author, ISBN = bookDto.ISBN, PublishedYear = bookDto.PublishedYear, AvailableCopies = bookDto.AvailableCopies };
            _context.Books.Add(book);
            await _context.SaveChangesAsync();
            return CreatedAtAction("GetBooks", new { id = book.BookId }, book);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetBooks()
        {
            return await _context.Books.Select(b => new
            {
                b.BookId,
                b.Title,
                b.Author,
                b.ISBN,
                b.PublishedYear,
                Availability = b.AvailableCopies - b.BorrowRecords.Count(br => !br.IsReturned) > 0 ? "Available" : "Unavailable"
            }).ToListAsync();
        }
    }
}
