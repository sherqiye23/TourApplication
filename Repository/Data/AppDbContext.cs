using Domain.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace Repository.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<RegisterModel> Users { get; set; }
        public DbSet<BookingModel> Bookings { get; set; }
        public DbSet<TourModel> Tours { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("" +
                "Server=localhost\\SQLEXPRESS;" +
                "Database=TourAppTSE101DB;" +
                "Trusted_Connection=True;" +
                "TrustServerCertificate=True;");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<RegisterModel>()
                .Property(x => x.Email)
                .HasMaxLength(254);
            modelBuilder.Entity<RegisterModel>()
                .HasIndex(x => x.Email)
                .IsUnique();
            modelBuilder.Entity<BookingModel>()
                .HasOne(x => x.Tour)
                .WithMany(x => x.Bookings)
                .HasForeignKey(x => x.TourId);
            modelBuilder.Entity<BookingModel>()
                .HasOne(x => x.Tour)
                .WithMany(x => x.Bookings)
                .HasForeignKey(x => x.TourId);
        }
    }
}
