using CerebusBlazorUI.Classes.Places;
using CerebusBlazorUI.Classes.User;
using Microsoft.EntityFrameworkCore;
using System;
using System.Configuration;
using Microsoft.Extensions.Configuration;
using System.Reflection.Metadata;

namespace CerebusBlazorUI.Utilities.Entity;

public class CerebusContext : DbContext
{
  public CerebusContext(DbContextOptions<CerebusContext> options)
    : base(options)
{ }
    public DbSet<User> Users { get; set; }
    public DbSet<USState> USStates { get; set; }
    public DbSet<UserRole> UserRoles { get; set; }

    //public DbSet<Publisher> Publisher { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
      //optionsBuilder.UseMySQL(Configuration["ConnectionStrings:"]);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
      base.OnModelCreating(modelBuilder);
      Seeder.Seed(modelBuilder);
    }
}
