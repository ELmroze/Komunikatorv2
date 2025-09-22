namespace frontKomunikatorv2.Models
{
    public class RefreshTokenRequsetDto
    {
        public required string AccessToken { get; set; }
        public required string RefreshToken { get; set; }
        public required string UserName { get; set; }
        public required string Email { get; set; }

        public RefreshTokenRequsetDto() { }
    }
}
