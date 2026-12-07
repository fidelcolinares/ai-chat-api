namespace MiniBot.Api.Models
{
    public class Conversation
    {
        public int Id { set; get; }
        public int UserId { set; get; }
        public User? User { set; get; }
        public string Title { set; get; }
        public DateTime CreatedAt { set; get; } = DateTime.UtcNow;
        public DateTime UpdatedAt { set; get; } = DateTime.UtcNow;

        public ICollection<Message> Messages { get; set; }
            = new List<Message>();
    }
}