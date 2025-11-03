using System.ComponentModel.DataAnnotations;

namespace LibraryApiProject.Models.DTOs
{
    public class BorrowRequestDto
    {
        [Required]
        public int MemberId { get; set; }
        [Required]
        public int BookId { get; set; }
    }
}
