namespace Portfolio.Api.Services.Interfaces
{
    public interface IAuthService
    {
        Task<bool> InitiateLoginAsync(string username, string password);
        Task<bool> ChangePasswordAsync(string username, string oldPassword, string newPassword);
        Task<string?> CompleteLoginAsync(string username, string userOtp);
    }
}
