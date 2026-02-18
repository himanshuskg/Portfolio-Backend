using Portfolio.Api.Data;

namespace Portfolio.Api.Services.Abstractions
{
    public abstract class UserCredentialBase
    {
        protected async Task UpdateStoredHashAsync(AppDbContext context, int userId, string newHash)
        {
            var user = await context.Users.FindAsync(userId);
            if (user != null)
            {
                user.PasswordHash = newHash;
                await context.SaveChangesAsync();
            }
        }
    }

}
