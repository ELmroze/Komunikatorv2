using Komunikatorv2.Entities;
using Komunikatorv2.Models;
using Komunikatorv2.Repositories.Interfaces;
using Komunikatorv2.Services.Interfaces;

namespace Komunikatorv2.Services
{
    public class MessageService : IMessageService
    {
        private readonly IMessageRepository _messageRepository;
        public MessageService(IMessageRepository messageRepository)
        {
            _messageRepository = messageRepository;
        }

        public async Task<List<Message>> GetChatMessages(int chatId)
        {
            List<Message> messages = await _messageRepository.GetChatMessages(chatId);
            if (messages is null || messages.Count == 0)
            {
                return null;
            }
            return messages;
        }

        public async Task<Message> AddMessage(MessageDto messageDto)
        {
            var messageR = new Message(messageDto.Text, messageDto.UserId, messageDto.ChatId);
            return await _messageRepository.AddMessage(messageR);
        }
    }
}
