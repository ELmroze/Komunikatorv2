namespace Komunikatorv2.Entities
{
    public class UserChat
    {
        public Guid UserId { get; set; }
        public virtual User User { get; set; }
        public int ChatId { get; set; }
        public virtual Chat Chat { get; set; }
        public UserChat(Guid userId, int chatId)
        {
            UserId = userId;
            ChatId = chatId;
        }
        public UserChat() { } // Default constructor for EF Core

    }
}
