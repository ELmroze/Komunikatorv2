namespace Komunikatorv2.Entities
{
    public class Chat
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<UserChat> UserChats { get; set; } = new List<UserChat>();
        public List<Message> Messages { get; set; } = new List<Message>();
        public Chat(int id, string name)
        {
            Id = id;
            Name = name;
            UserChats = new List<UserChat>();
            Messages = new List<Message>();
        }
        public Chat( string name)
        {
            Name = name;
            UserChats = new List<UserChat>();
            Messages = new List<Message>();
        }
    }
}
