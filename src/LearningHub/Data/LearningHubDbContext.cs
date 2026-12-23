using LearningHub.Models;
using Microsoft.EntityFrameworkCore;

namespace LearningHub.Data;

public sealed class LearningHubDbContext(DbContextOptions<LearningHubDbContext> options) : DbContext(options)
{
    public DbSet<LearningDirection> LearningDirections => Set<LearningDirection>();
    public DbSet<LearningLesson> Lessons => Set<LearningLesson>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<LearningDirection>().HasIndex(x => x.Key).IsUnique();
        modelBuilder.Entity<LearningDirection>().Property(x => x.Name).HasMaxLength(80).IsRequired();
        modelBuilder.Entity<LearningLesson>().Property(x => x.Title).HasMaxLength(200).IsRequired();
        modelBuilder.Entity<LearningLesson>().HasOne<LearningDirection>()
            .WithMany().HasForeignKey(x => x.LearningDirectionId).OnDelete(DeleteBehavior.Cascade);
    }
}
