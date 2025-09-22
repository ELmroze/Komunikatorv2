using System.ComponentModel.DataAnnotations;

namespace Komunikatorv2.Entities
{
    public class User
    {
        [Key]
        public Guid Id { get; set; }
        [Required(ErrorMessage = "Name is required")]
        public string Username { get; set; }
        [Required(ErrorMessage = "Password is required")]
        public string PasswordHash { get; set; }
        [Required(ErrorMessage = "Email is required")]
        public string Email { get; set; }

        public string? RefrechToken { get; set; }
        public DateTime? RefrechTokenExp { get; set; }

        public List<UserChat> UserChats { get; set; } = new List<UserChat>();
        public List<Message> Messages { get; set; } = new List<Message>();

        public User() { }
        public User( string username, string passwordHash, string email)
        {
            Username = username;
            PasswordHash = passwordHash;
            Email = email;
            UserChats = new List<UserChat>();
            Messages = new List<Message>();
        }
    }
}
