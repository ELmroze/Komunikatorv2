using Komunikatorv2.Entities;
using Microsoft.EntityFrameworkCore;

namespace Komunikatorv2.Repositories.Interfaces
{
    public interface IMessageRepository
    {
        public Task<List<Message>> GetChatMessages(int chatId);
        public Task<Message> AddMessage(Message message);
    }
}
