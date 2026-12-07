namespace MiniBot.Api.Models
{
    public class UserUsage
    {
        public int Id { set; get; }
        public int UserId { set; get; }
        public User? User { set; get; }
        public int PlanId { set; get; }
        public Plan? Plan { set; get; }
        public DateTime PeriodStart { set; get; }
        public long InputTokensUsed { set; get; }
        public long OutputTokensUsed { set; get; }
        public int RequestsUsed { set; get; }
    }
}