using System;
using UserService.Entities;
using Microsoft.EntityFrameworkCore;
using MeTube.UserService.Entities;

namespace UserService.Data;

public class ApplicationDbContext : DbContext
{
    public virtual DbSet<User> Users { get; set; }
    public virtual DbSet<Role> Roles { get; set; }
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base (options) {}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<User>(User =>
        {
            User.HasKey(e => e.Id);
            User.Property(e => e.Id).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<User>()
        .HasOne(u => u.Role)
        .WithMany()
        .HasForeignKey(u => u.RoleId);
        
        modelBuilder.Entity<Role>(Role =>{
            Role.HasKey(e => e.Id);
            Role.Property(e => e.Id).ValueGeneratedOnAdd();
        });

        Seed(modelBuilder);
    }
    private void Seed(ModelBuilder builder)
    {
        var user1 = new User { Email = "jorgen.sockerkaka@gmail.com", Password = "1", RoleId = 1, Id = 1 };
        var user2 = new User { Email = "john.dough@gmail.com", Password = "1", RoleId = 1, Id = 2 };
        var role1 = new Role { Id = 1, Title = "Admin"};
        var role2 = new Role { Id = 2, Title = "User"};
        builder.Entity<User>().HasData(user1, user2);
        builder.Entity<Role>().HasData(role1, role2);
    }
}
