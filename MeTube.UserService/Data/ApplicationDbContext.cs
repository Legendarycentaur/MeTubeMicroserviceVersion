using System;
using MeTube.UserService.Entities;
using Microsoft.EntityFrameworkCore;

namespace MeTube.UserService.Data;

public class ApplicationDbContext : DbContext
{
    public virtual DbSet<User> Users { get; set; }
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base (options) {}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<User>(User =>
        {
            User.HasKey(e => e.Id);
            User.Property(e => e.Id).ValueGeneratedOnAdd();
        });
        Seed(modelBuilder);
    }
    private void Seed(ModelBuilder builder)
    {
        var user1 = new User { Email = "jorgen.sockerkaka@gmail.com", Password = "1", RoleId = 1, Id = 1 };
        var user2 = new User { Email = "john.dough@gmail.com", Password = "1", RoleId = 1, Id = 2 };
        builder.Entity<User>().HasData(user1, user2);
    }
}
