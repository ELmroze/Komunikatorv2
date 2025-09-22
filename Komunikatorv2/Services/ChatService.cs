using Komunikatorv2.Entities;
using Komunikatorv2.Models;
using Komunikatorv2.Repositories.Interfaces;
using Komunikatorv2.Services.Interfaces;

namespace Komunikatorv2.Services
{
    public class ChatService : IChatService
    {
        private readonly IChatRepository _chatRepository;
        public ChatService(IChatRepository chatRepository)
        {
            _chatRepository = chatRepository;
        }

        public async Task<List<Chat>> GetUserChats(Guid userId)
        {
            List<Chat> chat= await _chatRepository.GetUserChats(userId);
            if(chat is null || chat.Count == 0)
            {
                return null;
            }
            return chat;
        }
        public Task<Chat> CreateChat(Guid userId1, ChatDto chatDto)
        {
            Chat chat = new Chat(chatDto.ChatName);
            return _chatRepository.CreateChat(userId1, chatDto, chat);
        }

        public async Task DeleteChat(int chatId)
        {
            await _chatRepository.DeleteChat(chatId);
        }
    }
}
