using System.ComponentModel.DataAnnotations;

namespace Portfolio.Api.DTOs
{
    public class ProjectCreateDto
    {
        [Required(ErrorMessage = "Title is mandatory.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Title must be between 3 and 100 characters.")]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(250, ErrorMessage = "Keep the short description punchy!")]
        public string ShortDescription { get; set; } = string.Empty;

        [Required]
        public string FullDescription { get; set; } = string.Empty;

        [Required]
        public string TechStack { get; set; } = string.Empty;

        [Url(ErrorMessage = "Please provide a valid GitHub URL.")]
        public string? GitHubUrl { get; set; }

        public string? LiveDemoUrl { get; set; }

        public string? ImagePath { get; set; }

        public bool IsFeatured { get; set; }
    }
}
