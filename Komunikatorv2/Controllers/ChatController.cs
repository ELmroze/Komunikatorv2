using Komunikatorv2.Entities;
using Komunikatorv2.Models;
using Komunikatorv2.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Komunikatorv2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatController : ControllerBase
    {
        private readonly IChatService _chatService;
        public ChatController(IChatService chatService)
        {
            _chatService = chatService;
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetYourChats()
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
            if (userIdClaim is null) return Unauthorized();

            var userId = Guid.Parse(userIdClaim.Value);

            var chats = await _chatService.GetUserChats(userId);

            if (chats is null)
            {
                return NotFound("No chats found");
            }
            return Ok(chats);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateChat([FromBody] ChatDto chat)
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
            if (userIdClaim is null) return Unauthorized();

            var userId1 = Guid.Parse(userIdClaim.Value);

            var createdChat = await _chatService.CreateChat(userId1, chat);
            return Created();
        }

        [Authorize]
        [HttpDelete("{chatId}")]
        public async Task<IActionResult> DeleteChat(int chatId)
        {
            await _chatService.DeleteChat(chatId);
            return NoContent();
        }
    }
}
