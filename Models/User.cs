namespace MiniBot.Api.Models
{
    public class User
    {
        public int Id { set; get; }
        public string Username { set; get; }
        public string Email { set; get; }
        public string Password { set; get; }
        public DateTime CreatedAt { set; get; } = DateTime.UtcNow;
    }
}
