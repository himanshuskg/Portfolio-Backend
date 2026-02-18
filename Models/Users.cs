using System.ComponentModel.DataAnnotations;

namespace Portfolio.Api.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        [Required, MaxLength(50)]
        public string Username { get; set; } = "Admin";
        [Required]
        public string PasswordHash { get; set; } = string.Empty;
        [Required, MaxLength(20)]
        public string Role { get; set; } = "Admin";
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;
    }
}