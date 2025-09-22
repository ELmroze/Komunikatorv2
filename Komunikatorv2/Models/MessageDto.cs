namespace Komunikatorv2.Models
{
    public class MessageDto
    {
        public string Text { get; set; } = string.Empty;
        public Guid UserId { get; set; }
        public int ChatId { get; set; }
    }
}
