using System.ComponentModel.DataAnnotations;

namespace LibraryApiProject.Models
{
    public class Member
    {
        [Key]
        public int MemberId { get; set; }
        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        [Required, EmailAddress, MaxLength(100)]
        public string Email { get; set; } = string.Empty;
        [MaxLength(15)]
        public string? Phone { get; set; }
        public DateTime JoinDate { get; set; } = DateTime.UtcNow;
        public ICollection<BorrowRecord> BorrowRecords { get; set; } = new List<BorrowRecord>();
    }
}
