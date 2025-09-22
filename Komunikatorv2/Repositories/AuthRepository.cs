using Komunikatorv2.Data;
using Komunikatorv2.Entities;
using Komunikatorv2.Models;
using Komunikatorv2.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Komunikatorv2.Repositories
{
    public class AuthRepository : IAuthRepository
    {
        readonly DataContext _context;
        public AuthRepository(DataContext context)
        {
            _context = context;
        }

        public async Task<User?> RegisterAsync(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<User?> LoginAsync(User user)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Username == user.Username);
        }
        public async Task<User?> ValidateRefreshTokenAsync(Guid userId, string refreshToken)
        {
            var user= await _context.Users.FindAsync(userId);
            if(user is null || user.RefrechToken != refreshToken || user.RefrechTokenExp <= DateTime.UtcNow)
            {
                return null;
            }
            return user;
        }

        public async Task<bool> UserExistsAsync(string username)
        {
            return await _context.Users.AnyAsync(u => u.Username == username);
        }

        public async Task SaveChangesAsync(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }
    }
}
