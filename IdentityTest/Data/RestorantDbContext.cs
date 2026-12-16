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
            builder.Entity<Sector>()
            .HasMany(s => s.Tables)
            .WithOne(t => t.Sector)
            .HasForeignKey(t => t.SectorId)
            .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Sector>()
                .Navigation(s => s.Tables)
                .AutoInclude();


            builder.Entity<Table>()
                .HasMany(t => t.Bookings)
                .WithMany(b => b.Tables)
                .UsingEntity<Dictionary<string, object>>(
                    "BookingTable",
                    j => j.HasOne<Booking>()
                          .WithMany()
                          .HasForeignKey("BookingsId")
                          .OnDelete(DeleteBehavior.Cascade),
                    j => j.HasOne<Table>()
                          .WithMany()
                          .HasForeignKey("TablesId")
                          .OnDelete(DeleteBehavior.Restrict)
                );

            builder.Entity<User>()
                .HasMany(u => u.Bookings)
                .WithOne(b => b.User)
                .HasForeignKey(b => b.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Table>().HasIndex(t => t.Number).IsUnique();

            base.OnModelCreating(builder);
        }

    }
}
