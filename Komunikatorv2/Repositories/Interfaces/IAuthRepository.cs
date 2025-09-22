using Komunikatorv2.Entities;

namespace Komunikatorv2.Repositories.Interfaces
{
    public interface IAuthRepository
    {
        public Task<User?> RegisterAsync(User user);
        public Task<User?> LoginAsync(User user);
        public Task<User?> ValidateRefreshTokenAsync(Guid userId, string refreshToken);
        public Task<bool> UserExistsAsync(string username);
        public Task SaveChangesAsync(User user);
    }
}
