using EasteryAdminPanel.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EasteryAdminPanel.Data
{
    public class ChefDbContext : IdentityDbContext<AppUser>
    {
        public ChefDbContext(DbContextOptions options) : base(options)
        {
        }

      public DbSet<Chef>Chefs { get; set; }
    }
}
