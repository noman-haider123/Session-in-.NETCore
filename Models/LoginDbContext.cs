using Microsoft.EntityFrameworkCore;

namespace Session.Models
{
    public class LoginDbContext : DbContext
    {
        public LoginDbContext(DbContextOptions options) : base(options)
        {
            
        }
        public DbSet<Login> Login { get; set; }
    }
}
