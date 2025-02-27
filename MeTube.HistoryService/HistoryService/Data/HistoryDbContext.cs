using Microsoft.EntityFrameworkCore;
using HistoryService.Entities;

namespace HistoryService.Data
{
    public class HistoryDbContext : DbContext
    {
        public HistoryDbContext(DbContextOptions<HistoryDbContext> options) : base(options) { }

        public DbSet<History> Histories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<History>().HasKey(h => new { h.UserId, h.VideoId });
        }
    }
}

