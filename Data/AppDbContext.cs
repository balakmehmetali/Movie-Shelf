using Microsoft.EntityFrameworkCore;
using MovieArchive.Models;

namespace MovieArchive.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Movie> Movies { get; set; }
    }
}
