namespace Komunikatorv2.Models
{
    public class RefreshTokenRequsetDto
    {
        public Guid UserId { get; set; }
        public required string RefreshToken { get; set; }
    }
}
