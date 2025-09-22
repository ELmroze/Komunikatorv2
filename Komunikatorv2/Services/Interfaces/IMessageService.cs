using Komunikatorv2.Entities;
using Komunikatorv2.Models;

namespace Komunikatorv2.Services.Interfaces
{
    public interface IMessageService
    {
        public Task<List<Message>> GetChatMessages(int chatId);
        public Task<Message> AddMessage(MessageDto messageDto);
    }
}
