using System.ComponentModel.DataAnnotations;

namespace Komunikatorv2.Entities
{
    public class Message
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Text { get; set; }
        [Required]
        public DateTime Time { get; set; }
        [Required]
        public Guid UserId { get; set; }
        public virtual User User { get; set; }
        [Required]
        public int ChatId { get; set; }
        public virtual Chat Chat { get; set; }

        public Message(int id, string text, Guid userId, int chatId)
        {
            Id = id;
            Text = text;
            UserId = userId;
            ChatId = chatId;
            Time = DateTime.Now;
        }
        public Message(string text, Guid userId, int chatId)
        {
            Text = text;
            UserId = userId;
            ChatId = chatId;
            Time = DateTime.Now;
        }

    }
}
