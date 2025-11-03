using System.ComponentModel.DataAnnotations;

namespace LibraryApiProject.Models.DTOs
{
    public class ReturnRequestDto
    {
        [Required]
        public int BorrowId { get; set; }
    }
}
