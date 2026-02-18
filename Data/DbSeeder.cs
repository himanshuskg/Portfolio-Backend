using Microsoft.AspNetCore.Identity;
using Portfolio.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Portfolio.Api.Data
{
    public static class DbSeeder
    {
        public static async Task SeedDataAsync(AppDbContext context, string adminEmail)
        {
            // 1. Seed the Admin User
            if (!await context.Users.AnyAsync(u => u.Username == "Admin"))
            {
                var adminUser = new User
                {
                    Username = "Admin",
                    Email = adminEmail,
                    Role = "Admin"
                };

                var hasher = new PasswordHasher<User>();
                adminUser.PasswordHash = hasher.HashPassword(adminUser, "Himanshu@2026");

                context.Users.Add(adminUser);
            }

            // 2. Seed the Projects (Your Cosmos Tracker)
            if (!await context.Projects.AnyAsync())
            {
                context.Projects.Add(new Project
                {
                    Title = "Cosmos Tracker",
                    ShortDescription = "A .NET tool for space enthusiasts to track celestial movements.",
                    TechStack = ".NET, SQL Server, React",
                    GitHubUrl = "https://github.com/Himanshuskg/",
                    CreatedOn = DateTime.UtcNow
                });
            }

            // 3. One single SaveChanges call for better performance
            await context.SaveChangesAsync();
        }
    }
}