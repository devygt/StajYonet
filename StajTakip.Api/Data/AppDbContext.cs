using Microsoft.EntityFrameworkCore;
using StajTakip.Api.Models;

namespace StajTakip.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Intern> Interns => Set<Intern>();

    public DbSet<WorkItem> WorkItems => Set<WorkItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Intern>()
            .HasIndex(intern => intern.Email)
            .IsUnique();

        modelBuilder.Entity<WorkItem>()
            .HasOne(workItem => workItem.Intern)
            .WithMany(intern => intern.WorkItems)
            .HasForeignKey(workItem => workItem.InternId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
