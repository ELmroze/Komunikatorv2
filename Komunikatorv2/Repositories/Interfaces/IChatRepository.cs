using Komunikatorv2.Entities;
using Komunikatorv2.Models;
using Microsoft.EntityFrameworkCore;

namespace Komunikatorv2.Repositories.Interfaces
{
    public interface IChatRepository
    {
        public Task<List<Chat>> GetUserChats(Guid userId);
        public Task<Chat> CreateChat(Guid userId1, ChatDto chatDto, Chat chat);
        public Task DeleteChat(int chatId);
    }
}
