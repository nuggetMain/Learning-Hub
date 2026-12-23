
using System;
using System.IO;
using LearningHub.Data;
using Microsoft.EntityFrameworkCore;

namespace LearningHub.Services;

public sealed class AppServices
{
    public string DataDirectory { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "LearningHub");

    public IDbContextFactory<LearningHubDbContext> DbFactory { get; }

    public AppServices()
    {
        Directory.CreateDirectory(DataDirectory);

        var databasePath = Path.Combine(DataDirectory, "learninghub.db");

        var options = new DbContextOptionsBuilder<LearningHubDbContext>()
            .UseSqlite($"Data Source={databasePath}")
            .Options;

        DbFactory = new SimpleDbContextFactory<LearningHubDbContext>(options);
    }

    public Task InitializeAsync() =>
        new DatabaseInitializer(DbFactory).InitializeAsync();
}

public sealed class SimpleDbContextFactory<TContext>(
    DbContextOptions<TContext> options) : IDbContextFactory<TContext>
    where TContext : DbContext
{
    public TContext CreateDbContext() =>
        (TContext)Activator.CreateInstance(typeof(TContext), options)!;

    public Task<TContext> CreateDbContextAsync(
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(CreateDbContext());
    }
}
