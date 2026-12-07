using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniBot.Api.Data;
using MiniBot.Api.DTOs;
using MiniBot.Api.Models;
using System.Numerics;

namespace MiniBot.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConversationsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ConversationsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "sub");
            var userId = int.Parse(userIdClaim!.Value);
            var conversations = await _context.Conversations
                .Where(c => c.UserId == userId)
                .Select(c => new
                {
                    c.Id,
                    c.Title,
                    c.CreatedAt
                })
                .ToListAsync();
            return Ok(conversations);
        }

        [Authorize]
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var conversation = await _context.Conversations
                .Where(c => c.Id == id)
                .Select(c => new
                {
                    Title = c.Title
                })
                .FirstOrDefaultAsync();

            if (conversation == null)
                return NotFound();

            return Ok(conversation);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create(ConversationDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "sub");

            var userId = int.Parse(userIdClaim!.Value);

            var conversation = new Conversation
            {
                UserId = userId,
                Title = dto.Title
            };

            _context.Conversations.Add(conversation);

            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Get),
                new { id = conversation.Id },
                conversation);

        }

        [Authorize]
        [HttpGet("{conversationId}/messages")]
        public async Task<IActionResult> GetMessages(int conversationId)
        {
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "sub");
            var userId = int.Parse(userIdClaim!.Value);
            var messages = await _context.Messages
                .Where(m => m.ConversationId == conversationId && m.Conversation!.UserId == userId)
                .OrderBy(m => m.CreatedAt)
                .Select(m => new
                {
                    m.Id,
                    m.Role,
                    m.Content,
                })
                .ToListAsync();

            var result = messages.Select(m => new
            {
                m.Id,
                Role = m.Role.ToString().ToLowerInvariant(),
                m.Content,
            });

            return Ok(result);
        }

    }
}
