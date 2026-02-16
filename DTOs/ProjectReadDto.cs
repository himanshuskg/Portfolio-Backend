namespace Portfolio.Api.DTOs
{
    public class ProjectReadDto : ProjectCreateDto
    {
        public int Id { get; set; }
        public DateTime CreatedOn { get; set; }
    }
}
