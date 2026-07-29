
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WebapiStarter.Models;

namespace WebapiStarter.Data
{
    #if (auth)
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    #else
        public class ApplicationDbContext : DbContext
    #endif
        {
            public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
                : base(options) { }
            #if (auth)
            public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
            #endif
        }
}
