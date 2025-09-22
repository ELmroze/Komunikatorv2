using Komunikatorv2.Entities;
using Komunikatorv2.Models;
using Komunikatorv2.Repositories.Interfaces;
using Komunikatorv2.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Komunikatorv2.Services
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _authRepository;
        private readonly IConfiguration _configuration;
     
        public AuthService(IAuthRepository authRepository, IConfiguration configuration)
        {
            _authRepository = authRepository;
            _configuration = configuration;
        }

        public async Task<User?> RegisterAsync(UserDto userDto)
        {
            if (await _authRepository.UserExistsAsync(userDto.Username))
            {
                return null;
            }

            var user = new User();
            var hashedPassword = new PasswordHasher<User>().HashPassword(user, userDto.Password);

            user.Email = userDto.Email;
            user.Username = userDto.Username;
            user.PasswordHash = hashedPassword;

            var registeredUser = await _authRepository.RegisterAsync(user);
            return registeredUser;
        }

        public async Task<TokenResponseDto?> LoginAsync(UserDto request)
        {
            var user1 = new User()
            {
                Username = request.Username,
                PasswordHash = request.Password,
                Email = request.Email
            };
            var user= await _authRepository.LoginAsync(user1);

            if (user is null)
            {
                return null;
            }

            if (new PasswordHasher<User>().VerifyHashedPassword(user, user.PasswordHash, request.Password) == PasswordVerificationResult.Failed)
            {
                return null;
            }

            return await CreateTokenResponse(user);
        }

        private async Task<TokenResponseDto> CreateTokenResponse(User? user)
        {
            return new TokenResponseDto
            {
                AccessToken = CreateToken(user),
                RefreshToken = await GenerateAndSaveRefreshTokenAsync(user!),
                Username = user!.Username,
                Email = user!.Email,
            };
        }

        public async Task<TokenResponseDto?> RefreshTokenAsync(RefreshTokenRequsetDto request)
        {
            var user = await _authRepository.ValidateRefreshTokenAsync(request.UserId, request.RefreshToken);
            if (user is null)
            {
                return null;
            }
            return await CreateTokenResponse(user);
        }

        private string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }

        private async Task<string> GenerateAndSaveRefreshTokenAsync(User user)
        {
            var refreshToken = GenerateRefreshToken();
            user.RefrechToken = refreshToken;
            user.RefrechTokenExp = DateTime.UtcNow.AddDays(7);
            await _authRepository.SaveChangesAsync(user);
            return refreshToken;
        }

        private string CreateToken(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email)
            };
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration.GetValue<string>("AppSettings:Token")!));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512);

            var tokenDescription = new JwtSecurityToken(
                issuer:_configuration.GetValue<string>("AppSettings:Issuer"),
                audience:_configuration.GetValue<string>("AppSettings:Audience"),
                claims: claims,
                expires: DateTime.Now.AddDays(1),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(tokenDescription);
        }
    }
}
