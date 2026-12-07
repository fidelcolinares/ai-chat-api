using MiniBot.Api.Enums;
using System.ComponentModel.DataAnnotations;

namespace MiniBot.Api.DTOs
{
    public class PlanDto
    {
        public PlanType Name { set; get; }
        [Required]
        public int DailyTokenLimit { set; get; }
        [Required]
        public int MonthlyTokenLimit { set; get; }
        [Required]
        public int MaxRequestsPerMinute { set; get; }
        [Required]
        public int MaxOutputTokens { set; get; }
    }
}
