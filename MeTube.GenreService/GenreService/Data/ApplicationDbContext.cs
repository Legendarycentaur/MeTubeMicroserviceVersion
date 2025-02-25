using MeTube.GenreService.Entities;
using Microsoft.EntityFrameworkCore;

namespace MeTube.GenreService.Data;

public class ApplicationDbContext : DbContext
{
     public virtual DbSet<Genre> Genres { get; set; }

     public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base (options) {}

     protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    
        modelBuilder.Entity<Genre>(genre =>
        {
            genre.HasKey(e => e.Id);  // Set primary key
            genre.Property(e => e.Id).ValueGeneratedOnAdd(); // Auto-increment Id
        });

        Seed(modelBuilder);
    }

    private void Seed(ModelBuilder builder)
    {
        var genre1 = new Genre { Id = 1, Name = "Animals" };
        var genre2 = new Genre { Id = 2, Name = "Gaming" };
        var genre3 = new Genre { Id = 3, Name = "Science" };
        var genre4 = new Genre { Id = 4, Name = "Memes" };
        var genre5 = new Genre { Id = 5, Name = "Programming" };
        var genre6 = new Genre { Id = 6, Name = "Other" };

        builder.Entity<Genre>().HasData(genre1, genre2, genre3, genre4, genre5, genre6);
    }
}
