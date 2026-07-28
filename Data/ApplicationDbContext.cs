using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WebapiStarter.Models;

namespace WebapiStarter.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

        //public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
        //{
        //    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        //    : base(options) { }
        //}
    }
}
