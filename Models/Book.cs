using System.ComponentModel.DataAnnotations;

namespace LibraryApiProject.Models
{
    public class Book
    {
        [Key]
        public int BookId { get; set; }
        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;
        [Required, MaxLength(100)]
        public string Author { get; set; } = string.Empty;
        [Required, MaxLength(13)]
        public string ISBN { get; set; } = string.Empty;
        public int PublishedYear { get; set; }
        [Range(0, int.MaxValue)]
        public int AvailableCopies { get; set; } = 1;
        public ICollection<BorrowRecord> BorrowRecords { get; set; } = new List<BorrowRecord>();
    }
}
