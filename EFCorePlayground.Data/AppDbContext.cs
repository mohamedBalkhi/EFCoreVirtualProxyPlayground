using System;
using EFCorePlayground.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace EFCorePlayground.Data;

public class AppDbContext : DbContext
{
    public DbSet<Issue> Issues { get; set; }
    public DbSet<Comment> Comments { get; set; }
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    public AppDbContext()
    {
    }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseNpgsql("Host=localhost;Database=efcoreplayground;Username=dev;Password=devpass")
                          .UseLazyLoadingProxies(); // Enable lazy loading!
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);


    }

}
