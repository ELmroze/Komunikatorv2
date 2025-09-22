using System.ComponentModel.DataAnnotations;

namespace frontKomunikatorv2.Models
{
    public class UserDto
    {
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string Email { get; set; }
    }
}
