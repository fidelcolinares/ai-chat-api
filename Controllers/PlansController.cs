using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniBot.Api.Data;
using MiniBot.Api.DTOs;
using MiniBot.Api.Models;

namespace MiniBot.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlansController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public PlansController(ApplicationDbContext context)
        {
            _context = context;
        }

        [Authorize]
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var plan = await _context.Plans.Where(p => p.Id == id)
                    .Select(p => new PlanDto
                    {
                        Name = p.Name,
                        DailyTokenLimit = p.DailyTokenLimit,
                        MonthlyTokenLimit = p.MonthlyTokenLimit,
                        MaxRequestsPerMinute = p.MaxRequestsPerMinute,
                        MaxOutputTokens = p.DailyTokenLimit
                    })
                    .FirstOrDefaultAsync();

            if (plan == null)
                return NotFound();

            return Ok(plan);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create(PlanDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var isPlanExist = await _context.Plans.AnyAsync(p => p.Name == dto.Name);

            if(isPlanExist)
                return BadRequest(new { Message = "Plan with the same name already exists." });

            var plan = new Plan
            {
                Name = dto.Name,
                DailyTokenLimit = dto.DailyTokenLimit,
                MonthlyTokenLimit = dto.MonthlyTokenLimit,
                MaxRequestsPerMinute = dto.MaxRequestsPerMinute,
                MaxOutputTokens = dto.MaxOutputTokens
            };

            _context.Plans.Add(plan);

            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Get),
                new { id = plan.Id },
                plan);

        }

    }
}
