using LibraryApiProject.Data;
using LibraryApiProject.Models;
using LibraryApiProject.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LibraryApiProject.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class MembersController : ControllerBase
    {
        private readonly LibraryDbContext _context;
        public MembersController(LibraryDbContext context) { _context = context; }

        [HttpPost]
        public async Task<ActionResult<Member>> PostMember(MemberDto memberDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var member = new Member { Name = memberDto.Name, Email = memberDto.Email, Phone = memberDto.Phone };
            _context.Members.Add(member);
            await _context.SaveChangesAsync();
            return CreatedAtAction("PostMember", new { id = member.MemberId }, member);
        }
    }
}
