using Komunikatorv2.Entities;
using Komunikatorv2.Models;

namespace Komunikatorv2.Services.Interfaces
{
    public interface IAuthService
    {
        public Task<User?> RegisterAsync(UserDto userDto);
        public Task<TokenResponseDto?> LoginAsync(UserDto request);
        public Task<TokenResponseDto?> RefreshTokenAsync(RefreshTokenRequsetDto request);
    }
}
