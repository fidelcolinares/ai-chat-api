using System.ComponentModel.DataAnnotations;

namespace MiniBot.Api.DTOs
{
    public class UserDto
    {
        [Required]
        public string Username { set; get; }
        [Required]
        public string Email { set; get; }
        [Required]
        public string Password { set; get; }
    }
}
