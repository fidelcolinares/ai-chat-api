using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniBot.Api.Data;
using MiniBot.Api.DTOs;
using MiniBot.Api.Models;
using MiniBot.Api.Response;
using MiniBot.Api.Services;
using MiniCRM.Server.DTOs;
using MiniCRM.Server.Response;
using System.Numerics;

namespace MiniBot.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IJwtService _jwtService;

        public UsersController(ApplicationDbContext context, IJwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var user = await _context.Users.Where(u => u.Id == id)
                    .Select(u  => new UserDto
                    {
                        Username = u.Username,
                        Email = u.Email
                    })
                    .FirstOrDefaultAsync();

            if (user == null)
                return NotFound();

            return Ok(user);
        }


        [HttpPost("register")]
        public async Task<IActionResult> Register(UserDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var isEmailExist = await _context.Users.AnyAsync(u => u.Email == dto.Email);

            var hasher = new PasswordHasher<User>();

            var user = new User
            {
                Username = dto.Username,
                Email = dto.Email,
            };
            user.Password = hasher.HashPassword(user, dto.Password);

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Get),
                new { id = user.Id },
                user);

        }   

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (user == null)
                return Unauthorized(new { message = "Invalid email or password." });

            var hasher = new PasswordHasher<User>();
            var result = hasher.VerifyHashedPassword(user, user.Password, dto.Password);

            if (result == PasswordVerificationResult.Failed)
                return Unauthorized(new { message = "Invalid email or password." });
            var accessToken = await _jwtService.GenerateAccessTokenAsync(user);
            var refreshToken = await _jwtService.GenerateRefreshTokenAsync(user.Id);

            return Ok(new LoginResponse
            {
                AccessToken = accessToken.Token,
                RefreshToken = refreshToken.Token,
                AccessTokenExpiresAt = accessToken.Expires,
                RefreshTokenExpiresAt = refreshToken.Expires
            });
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh(RefreshTokenDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var refreshToken = await _context.RefreshTokens
                .FirstOrDefaultAsync(t => t.Token == dto.RefreshToken);

            if (refreshToken == null)
                return Unauthorized(new { message = "Invalid refresh token." });

            var user = await _context.Users.FindAsync(refreshToken.UserId);

            if (user == null)
                return Unauthorized(new { message = "User not found." });

            var newAccessToken = await _jwtService.GenerateAccessTokenAsync(user);
            var newRefreshToken = await _jwtService.GenerateRefreshTokenAsync(user.Id);

            _context.RefreshTokens.Remove(refreshToken);
            await _context.SaveChangesAsync();

            return Ok(new LoginResponse
            {
                AccessToken = newAccessToken.Token,
                RefreshToken = newRefreshToken.Token,
                AccessTokenExpiresAt = newAccessToken.Expires,
                RefreshTokenExpiresAt = newRefreshToken.Expires
            });
        }

        [Authorize]
        [HttpGet("me")]
        public async Task<IActionResult> Me()
        {
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "sub");

            if (userIdClaim == null)
                return Unauthorized(new { message = "User ID claim not found." });
            if (!int.TryParse(userIdClaim.Value, out int userId))
                return Unauthorized(new { message = "Invalid user ID claim." });
            var user = await _context.Users
                .Where(u => u.Id == userId)
                .Select(u => new UserDto
                {
                    Username = u.Username,
                    Email = u.Email
                })
                .FirstOrDefaultAsync();
            if (user == null)
                return NotFound(new { message = "User not found." });
            return Ok(new
            {
                user.Username,
                user.Email
            });
        }

        [Authorize]
        [HttpPost("subscribe")]
        public async Task<IActionResult> Subscribe(UserUsageDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "sub");
            var userId = int.Parse(userIdClaim!.Value);

            var user = await _context.Users.FindAsync(userId);

            if (user == null)
                return NotFound(new { message = "User not found." });

            var userUsage = await _context.UserUsages
                .FirstOrDefaultAsync(u => u.UserId == user.Id);

            if (userUsage == null)
            {
                // User has no plan assignment yet, so create one.
                userUsage = new UserUsage
                {
                    UserId = user.Id,
                    PlanId = dto.PlanId,
                    PeriodStart = DateTime.UtcNow,
                    InputTokensUsed = 0,
                    OutputTokensUsed = 0,
                    RequestsUsed = 0
                };

                _context.UserUsages.Add(userUsage);
            }
            else if (userUsage.PlanId == dto.PlanId)
            {
                // User already has this plan.
                return BadRequest(new
                {
                    message = "You already have this plan."
                });
            }
            else
            {
                var planExists = await _context.Plans
                    .AnyAsync(p => p.Id == dto.PlanId);

                if (!planExists)
                {
                    return BadRequest(new
                    {
                        message = "Invalid PlanId. The selected plan does not exist."
                    });
                }
                // User has a different plan, so update it.
                userUsage.PlanId = dto.PlanId;
            }

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Subscription updated successfully."
            });
        }

    }
}