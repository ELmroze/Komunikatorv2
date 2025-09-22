using frontKomunikatorv2.Models;
using System.Net.Mime;
using System.Text;
using System.Text.Json;

namespace frontKomunikatorv2.Services
{
    public class UserService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        
        public UserService(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public RefreshTokenRequsetDto refreshTokenRequsetDto;

        public async Task Register(UserDto userDto)
        {
            var url = "http://localhost:7043/api/User/register";
            var client = _httpClientFactory.CreateClient();
            client.PostAsync(url,
                             new StringContent(JsonSerializer.Serialize(userDto),
                             Encoding.UTF8, MediaTypeNames.Application.Json))
                .ContinueWith(task =>
                 {
                     if (task.Result.IsSuccessStatusCode)
                     {
                         Console.WriteLine("User created successfully.");
                     }
                     else
                     {
                         Console.WriteLine($"Error creating user: {task.Result.ReasonPhrase}");
                     }
                 });
            
        }

        public async Task<RefreshTokenRequsetDto?> Login(UserDto userDto)
        {
            var url = "http://localhost:7043/api/User/login";
            var client = _httpClientFactory.CreateClient();
            var response = await client.PostAsync(url,
                             new StringContent(JsonSerializer.Serialize(userDto),
                             Encoding.UTF8, MediaTypeNames.Application.Json));
            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync();
                var tokenResponse = JsonSerializer.Deserialize<RefreshTokenRequsetDto>(responseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                if (tokenResponse != null)
                {
                    refreshTokenRequsetDto = new RefreshTokenRequsetDto
                    {
                        AccessToken = tokenResponse.AccessToken,
                        RefreshToken = tokenResponse.RefreshToken,
                        UserName = tokenResponse.UserName,
                        Email = tokenResponse.Email,
                    };
                }
                return tokenResponse;
            }
            else
            {
                Console.WriteLine($"Error logging in: {response.ReasonPhrase}");
                return null;
            }
        }
    }
}
