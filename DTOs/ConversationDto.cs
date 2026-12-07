using MiniBot.Api.Models;
using System.ComponentModel.DataAnnotations;

namespace MiniBot.Api.DTOs
{
    public class ConversationDto
    {
        [Required]
        public string Title { set; get; }
    }
}
