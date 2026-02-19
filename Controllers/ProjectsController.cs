using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Portfolio.Api.Data;
using Portfolio.Api.Models;
using Portfolio.Api.DTOs;

namespace Portfolio.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProjectsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProjectReadDto>>> GetProjects()
        {
            var projects = await _context.Projects.ToListAsync();
            return Ok(projects.Select(p => MapToReadDto(p)));
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<ProjectReadDto>> CreateProject(ProjectCreateDto dto)
        {
            var project = new Project
            {
                Title = dto.Title,
                ShortDescription = dto.ShortDescription,
                FullDescription = dto.FullDescription,
                TechStack = dto.TechStack,
                GitHubUrl = dto.GitHubUrl,
                LiveDemoUrl = dto.LiveDemoUrl,
                ImagePath = dto.ImagePath,
                IsFeatured = dto.IsFeatured,
                CreatedOn = DateTime.UtcNow
            };

            _context.Projects.Add(project);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetProjects), new { id = project.Id }, MapToReadDto(project));
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProject(int id)
        {
            var project = await _context.Projects.FindAsync(id);
            if (project == null) return NotFound();

            _context.Projects.Remove(project);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // Helper Method for Mapping
        private static ProjectReadDto MapToReadDto(Project p) => new ProjectReadDto
        {
            Id = p.Id,
            Title = p.Title,
            ShortDescription = p.ShortDescription,
            FullDescription = p.FullDescription,
            TechStack = p.TechStack,
            GitHubUrl = p.GitHubUrl,
            LiveDemoUrl = p.LiveDemoUrl,
            ImagePath = p.ImagePath,
            IsFeatured = p.IsFeatured,
            CreatedOn = p.CreatedOn
        };
    }
}