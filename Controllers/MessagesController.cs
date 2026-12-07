using Azure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;
using Microsoft.ML.Tokenizers;
using MiniBot.Api.Data;
using MiniBot.Api.DTOs;
using MiniBot.Api.Enums;
using MiniBot.Api.Models;
using MiniBot.Api.Services;
using OpenAI;
using System.ClientModel;

namespace MiniBot.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MessagesController : ControllerBase
    {
        private readonly ChatService _chatService;
        private readonly ApplicationDbContext _context;

        public MessagesController(ChatService chatService, ApplicationDbContext context)
        {
            _chatService = chatService;
            _context = context;
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "sub");
            var userId = int.Parse(userIdClaim!.Value);
            var messages = await _context.Messages
                .Where(m => m.Conversation!.UserId == userId)
                .Select(m => new
                {
                    m.Id,
                    m.ConversationId,
                    m.Role,
                    m.Content,
                })
                .ToListAsync();
            return Ok(messages);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create(MessageDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "sub");
            var userId = int.Parse(userIdClaim!.Value);

            try
            {
                var result = await _chatService.GetResponseAsync(dto, userId);
                return Ok(result);
            }
            catch (ChatException ex)
            {
                return StatusCode(ex.StatusCode, new { message = ex.Message });
            }

        }

    }
}