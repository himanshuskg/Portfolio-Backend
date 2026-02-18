using System.ComponentModel.DataAnnotations;

public class Feedback
{
    [Key]
    public int Id { get; set; }

    [EmailAddress]
    public string? UserEmail { get; set; } // Optional: visitors might want to stay anonymous

    [Range(1, 5)]
    public int Rating { get; set; }

    [MaxLength(500)]
    public string Comment { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}