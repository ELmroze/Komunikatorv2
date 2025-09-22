using Komunikatorv2.Entities;
using Komunikatorv2.Models;
using Komunikatorv2.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Komunikatorv2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MessageController : ControllerBase
    {
        private readonly IMessageService _messageService;
        public MessageController(IMessageService messageService)
        {
            _messageService = messageService;
        }

        [Authorize]
        [HttpGet("{chatId}")]
        public async Task<IActionResult> GetMessages(int chatId)
        {
            var messages = await _messageService.GetChatMessages(chatId);
            if (messages is null || messages.Count == 0)
            {
                return NotFound("No messages found");
            }
            return Ok(messages);

        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> AddMessage([FromBody]MessageDto messageDto)
        {
            var newMessage = await _messageService.AddMessage(messageDto);
            if (newMessage is null)
            {
                return BadRequest("Failed to add message");
            }
            return Created();
        }

    }
}
