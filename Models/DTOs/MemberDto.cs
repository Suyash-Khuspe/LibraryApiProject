using System.ComponentModel.DataAnnotations;

namespace LibraryApiProject.Models.DTOs
{
    public class MemberDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
    }
}
