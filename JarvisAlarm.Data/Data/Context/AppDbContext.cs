using System;
using JarvisAlarm.Data.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace JarvisAlarm.Data.Data.Context;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<User> Users { get; set; }
    public DbSet<Alarm> Alarms { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Alarm>()
            .Property(a => a.Active)
            .HasComputedColumnSql("CASE WHEN [DD] IS NULL THEN CAST(1 AS BIT) ELSE CAST(0 AS BIT) END", stored: true);
        modelBuilder.Entity<User>()
            .Property(a => a.Active)
            .HasComputedColumnSql("CASE WHEN [DD] IS NULL THEN CAST(1 AS BIT) ELSE CAST(0 AS BIT) END",stored: true);

    }
}
