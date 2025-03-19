using System;
using MeTube.VideoUpload.Entities;
using Microsoft.EntityFrameworkCore;

namespace MeTube.UserService.Data;

public class ApplicationDbContext : DbContext
{
    public virtual DbSet<Video> Videos { get; set; }
    public virtual DbSet<Like> Likes { get; set; }
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base (options) {}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Video>().HasKey(x => x.Id);
        modelBuilder.Entity<Video>().Property(x => x.Id).ValueGeneratedOnAdd();

        modelBuilder.Entity<Like>().HasKey(x => new{x.VideoId, x.UserId});
        //modelBuilder.Entity<Like>().HasOne(x => x.Video).WithMany(x => x.LikesList).HasForeignKey(x => x.VideoId).OnDelete(DeleteBehavior.Cascade);
        
        Seed(modelBuilder);
    }
    private void Seed(ModelBuilder builder)
    {
        
    }
}
