using Komunikatorv2.Data;
using Komunikatorv2.Entities;
using Komunikatorv2.Models;
using Komunikatorv2.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Komunikatorv2.Repositories
{
    public class ChatRepository : IChatRepository
    {
        private readonly DataContext _context;

        public ChatRepository(DataContext context)
        {
            _context = context;
        }

        public async Task<List<Chat>> GetUserChats(Guid userId)
        {
            var chats = await _context.UserChats
                .Where(uc => uc.UserId == userId)
                .Select(uc => uc.Chat)
                .ToListAsync();
            return chats;
        }

        public async Task<Chat> CreateChat(Guid userId1, ChatDto chatDto, Chat chat)
        {
            var id = _context.Users
                .Where(u => u.Username == chatDto.UserName && u.Email == chatDto.Email)
                .Select(u => u.Id)
                .FirstOrDefaultAsync();
            Guid userId2 = Guid.Parse(id.Result.ToString());

            _context.Chats.Add(chat);
            await _context.SaveChangesAsync();
            _context.UserChats.Add(new UserChat { UserId = userId1, ChatId = chat.Id });
            _context.UserChats.Add(new UserChat { UserId = userId2, ChatId = chat.Id });
            await _context.SaveChangesAsync();
            return chat;
        }

        public async Task DeleteChat(int chatId)
        {
            var chat = await _context.Chats.FindAsync(chatId);
            if (chat != null)
            {
                _context.Chats.Remove(chat);
                await _context.SaveChangesAsync();
            }
        }
    }
}
