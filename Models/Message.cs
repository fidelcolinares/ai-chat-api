using MiniBot.Api.Enums;

namespace MiniBot.Api.Models
{
    public class Message
    {
        public int Id { get; set; }
        public int? ConversationId { get; set; }
        public Conversation? Conversation { get; set; }
        public MessageRole Role { get; set; } = MessageRole.System;
        public string Content { get; set; }
        public int? InputTokens { get; set; }
        public int? OutputTokens { get; set; }
        public DateTime CreatedAt { get; set; }

        public ICollection<UsageRecord> UsageRecords { get; set; }
        = new List<UsageRecord>();

    }
}
