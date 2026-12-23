using LearningHub.Models;
using Microsoft.EntityFrameworkCore;

namespace LearningHub.Data;

public sealed class DatabaseInitializer(IDbContextFactory<LearningHubDbContext> factory)
{
    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        await db.Database.EnsureCreatedAsync(cancellationToken);
        if (await db.LearningDirections.AnyAsync(cancellationToken)) return;

        db.LearningDirections.AddRange(
            new LearningDirection { Key = "english", Name = "Английский", StartingLevel = "B1", TargetLevel = "C1", CurrentModule = "Переход B1 → B2" },
            new LearningDirection { Key = "slovak", Name = "Словацкий", StartingLevel = "A0", TargetLevel = "B1", CurrentModule = "Год 1 · Основы A0 → A1" },
            new LearningDirection { Key = "csharp", Name = "C#", StartingLevel = "С нуля", TargetLevel = "Практическая разработка", CurrentModule = "Основы программирования" },
            new LearningDirection { Key = "python", Name = "Python", StartingLevel = "С нуля", TargetLevel = "Самостоятельная разработка", CurrentModule = "Основы Python" },
            new LearningDirection { Key = "rust", Name = "Rust", StartingLevel = "С нуля", TargetLevel = "Практические приложения", CurrentModule = "Введение в программирование" }
        );
        await db.SaveChangesAsync(cancellationToken);
    }
}
