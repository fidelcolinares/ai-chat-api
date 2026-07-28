using Microsoft.AspNetCore.Identity;
using System.Reflection;

namespace WebapiStarter.Models
{
    public class ApplicationUser : IdentityUser
    {
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string FullName { get; set; }
        public string? Gender { get; set; }
        public string? ImageUrl { get; set; }
    }
}
