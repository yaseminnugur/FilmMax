using Microsoft.EntityFrameworkCore;
using FilmMax.Models; // Bunu EKLEDİK ✅

namespace FilmMax.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Film> Filmler { get; set; }
        public DbSet<Favorite> Favoriler { get; set; }
        public DbSet<Vote> Puanlar { get; set; }
        // Models/ApplicationDbContext.cs
        public DbSet<User> Users { get; set; }



    }
}
