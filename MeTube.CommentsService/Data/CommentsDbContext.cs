using Microsoft.EntityFrameworkCore;

public class CommentsDbContext : DbContext
{
    public DbSet<Comment> Comments { get; set; }
    public CommentsDbContext(DbContextOptions<CommentsDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    }
    
}