using LibraryApiProject.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryApiProject.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        private readonly LibraryDbContext _context;
        public ReportsController(LibraryDbContext context) { _context = context; }

        [HttpGet("top-borrowed")]
        public async Task<ActionResult> TopBorrowed()
        {
            var top = await _context.BorrowRecords.GroupBy(br => br.BookId)
                .Select(g => new { BookId = g.Key, Count = g.Count(), Title = _context.Books.First(b => b.BookId == g.Key).Title })
                .OrderByDescending(x => x.Count).Take(5).ToListAsync();
            return Ok(top);
        }

        [HttpGet("overdue")]
        public async Task<ActionResult> Overdue()
        {
            var overdue = await _context.BorrowRecords
                .Where(br => !br.IsReturned && EF.Functions.DateDiffDay(br.BorrowDate, DateTime.UtcNow) > 14)
                .Select(br => new { br.Book.Title, br.Member.Name, br.Member.Email, br.BorrowDate, DueDate = br.BorrowDate.AddDays(14) })
                .ToListAsync();
            return Ok(overdue);
        }
    }
}
