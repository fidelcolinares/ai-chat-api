using MiniBot.Api.Enums;

namespace MiniBot.Api.Models
{
    public class Plan
    {
        public int Id { set; get; }
        public PlanType Name { set; get; } = PlanType.Free;
        public int DailyTokenLimit { set; get; }
        public int MonthlyTokenLimit { set; get; }
        public int MaxRequestsPerMinute { set; get; }
        public int MaxOutputTokens { set; get; }

    }
}
