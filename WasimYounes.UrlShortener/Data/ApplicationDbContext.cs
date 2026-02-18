using Microsoft.EntityFrameworkCore;
using WasimYounes.UrlShortener.Models;

namespace WasimYounes.UrlShortener.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<ShortUrl> ShortUrls { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Creating a Unique Index on the ShortCode column
            // This is critical for the 10,000 requests/sec requirement.
            // It ensures that URL redirection lookups are performed in constant or 
            // logarithmic time, preventing database bottlenecks under high load.
            modelBuilder.Entity<ShortUrl>()
                .HasIndex(u => u.ShortCode)
                .IsUnique();
        }
    }
}
