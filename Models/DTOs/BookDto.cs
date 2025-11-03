using System.ComponentModel.DataAnnotations;

namespace LibraryApiProject.Models.DTOs
{
    public class BookDto
    {
        [Required]
        public string Title { get; set; } = string.Empty;
        [Required]
        public string Author { get; set; } = string.Empty;
        [Required]
        public string ISBN { get; set; } = string.Empty;
        public int PublishedYear { get; set; }
        [Range(0, int.MaxValue)]
        public int AvailableCopies { get; set; } = 1;
    }
}
