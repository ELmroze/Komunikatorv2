using Komunikatorv2.Entities;
using Komunikatorv2.Models;

namespace Komunikatorv2.Services.Interfaces
{
    public interface IChatService
    {
        public Task<List<Chat>> GetUserChats(Guid userId);
        public Task<Chat> CreateChat(Guid userId1, ChatDto chatDto);
        public Task DeleteChat(int chatId);
    }
}
