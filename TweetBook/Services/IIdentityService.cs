using TweetBook.Domain;

namespace TweetBook.Services
{
    public interface IIdentityService
    {
        public Task<AuthenticationResult> RegisterAsync(string Email, string Pass);
        public Task<AuthenticationResult> LoginAsync(string Email, string Pass);
        public Task<AuthenticationResult> RefreshTokenAsync(string Token, string RefreshToken);
    }
}
