using MiniBot.Api.Enums;

namespace MiniBot.Api.Models
{
    public class UsageRecord
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User? User { get; set; }
        public int MessageId { get; set; }
        public Message? Message { get; set; }
        public ModelName ModelName { get; set; } = ModelName.NvidiaNemotron35LightningFree;
        public int InputTokens { get; set; }
        public int OutputTokens { get; set; }
        public int TotalTokens { get; set; }
        public decimal EstimatedCost { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public Status Status { get; set; } = Status.Success;
    }
}