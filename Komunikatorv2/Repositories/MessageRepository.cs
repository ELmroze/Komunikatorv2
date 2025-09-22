using Komunikatorv2.Data;
using Komunikatorv2.Entities;
using Komunikatorv2.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Komunikatorv2.Repositories
{
    public class MessageRepository : IMessageRepository
    {
        private readonly DataContext _context;
        public MessageRepository(DataContext context)
        {
            _context = context;
        }

        public async Task<List<Message>> GetChatMessages(int chatId)
        {
            return await _context.Messages
                .Where(m => m.ChatId == chatId)
                .OrderBy(m => m.Time)
                .ToListAsync();
        }

        public async Task<Message> AddMessage(Message message)//pomimmo dodawania wiadomości sprawdza ile jest ich i usuwa ich tyle by nie przekraczało 10 wiadomości
        {
            _context.Messages.Add(message);

            var toDelate = await _context.Messages
                .Where(m => m.ChatId == message.ChatId)
                .OrderBy(m => m.Time)
                .Skip(10)
                .ToListAsync();
            if (toDelate.Any())
            {
                _context.Messages.RemoveRange(toDelate);
            }
            await _context.SaveChangesAsync();
            return message;
        }


    }
}
