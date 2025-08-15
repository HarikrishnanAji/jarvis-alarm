using System;
using JarvisAlarm.Data.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace JarvisAlarm.Data.Data.Context;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<User> Users { get; set; }
    public DbSet<Alarm> Alarms { get; set; }
}
