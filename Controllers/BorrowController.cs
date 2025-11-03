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
    public class BorrowController : ControllerBase
    {
        private readonly LibraryDbContext _context;
        public BorrowController(LibraryDbContext context) { _context = context; }

        [HttpPost]
        public async Task<ActionResult> Borrow(BorrowRequestDto request)
        {
            var book = await _context.Books.Include(b => b.BorrowRecords).FirstOrDefaultAsync(b => b.BookId == request.BookId);
            if (book == null) return NotFound("Book not found");
            if (book.BorrowRecords.Count(br => !br.IsReturned) >= book.AvailableCopies) return BadRequest("Not available");

            var member = await _context.Members.FindAsync(request.MemberId);
            if (member == null) return NotFound("Member not found");

            var record = new BorrowRecord { MemberId = request.MemberId, BookId = request.BookId };
            _context.BorrowRecords.Add(record);
            await _context.SaveChangesAsync();
            return Ok(new { record.BorrowId });
        }

        [HttpPost("return")]
        public async Task<ActionResult> Return(ReturnRequestDto request)
        {
            var record = await _context.BorrowRecords.FindAsync(request.BorrowId);
            if (record == null || record.IsReturned) return BadRequest("Invalid borrow record");

            record.IsReturned = true;
            record.ReturnDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return Ok("Returned");
        }
    }
}
