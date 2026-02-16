namespace Portfolio.Api.Models
{
    public class Project
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string ShortDescription { get; set; } = string.Empty; // For the card view
        public string FullDescription { get; set; } = string.Empty;  // For a detailed modal/page

        // Skill tagging (Professional approach: Store as comma-separated or JSON string)
        public string TechStack { get; set; } = string.Empty;

        public string? GitHubUrl { get; set; }
        public string? LiveDemoUrl { get; set; } // See handling below

        // Metadata
        public string? ImagePath { get; set; } // Path to a screenshot
        public bool IsFeatured { get; set; }   // To highlight your best work
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    }
}