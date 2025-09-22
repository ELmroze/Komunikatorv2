namespace Komunikatorv2.Models
{
    public class TokenResponseDto
    {
        public required string AccessToken { get; set; }
        public required string RefreshToken { get; set; }

        public required string Username { get; set; }
        public required string Email { get; set; }
    }
}
