using Microsoft.EntityFrameworkCore;
using UpskillApi.Models;

namespace UpskillApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> opts) : base(opts) { }

    public DbSet<User> Users { get; set; }
    public DbSet<Job> Jobs { get; set; }
    public DbSet<Skill> Skills { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Relação N:N entre User e Skill
        modelBuilder.Entity<User>()
            .HasMany(u => u.Skills)
            .WithMany(s => s.Users);

        // Relação N:N entre Job e RequiredSkills (auto-referenciando Skills)
        modelBuilder.Entity<Job>()
            .HasMany(j => j.RequiredSkills)
            .WithMany();
    }
}