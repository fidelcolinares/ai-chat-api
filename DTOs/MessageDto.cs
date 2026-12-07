using MiniBot.Api.Enums;
using MiniBot.Api.Models;
using System.ComponentModel.DataAnnotations;

namespace MiniBot.Api.DTOs
{
    public class MessageDto
    {
        public int? ConversationId { set; get; }
        [Required]
        public string Content { set; get; }
        
    }
}
