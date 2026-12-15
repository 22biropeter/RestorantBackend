using IdentityTest.Models;
using IdentityTest.Models.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RestorantBackend.Models;

namespace IdentityTest.Data
{
    public class RestorantDbContext : IdentityDbContext<User, IdentityRole, string>
    {
        public RestorantDbContext(DbContextOptions<RestorantDbContext> options) : base(options)
        {
        }

        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Table> Tables { get; set; }
        public DbSet<Sector> Sectors { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
        }

    }
}
