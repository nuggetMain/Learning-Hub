using LearningHub.Data;
using Microsoft.EntityFrameworkCore;

namespace LearningHub.Services;

public sealed class AppServices
{
    public string DataDirectory { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "LearningHub");
    public IDbContextFactory<LearningHubDbContext> DbFactory { get; }

    public AppServices()
    {
        Directory.CreateDirectory(DataDirectory);
        var databasePath = Path.Combine(DataDirectory, "learninghub.db");
        DbFactory = new PooledDbContextFactory<LearningHubDbContext>(
            new DbContextOptionsBuilder<LearningHubDbContext>()
                .UseSqlite($"Data Source={databasePath}")
                .Options);
    }

    public Task InitializeAsync() => new DatabaseInitializer(DbFactory).InitializeAsync();
}
