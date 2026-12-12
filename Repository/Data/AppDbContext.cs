using Domain.Models;
using Domain.Models.Base_Entities;
using Microsoft.EntityFrameworkCore;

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
    }
}
