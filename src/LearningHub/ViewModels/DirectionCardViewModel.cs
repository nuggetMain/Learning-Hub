using LearningHub.Models;

namespace LearningHub.ViewModels;

public sealed class DirectionCardViewModel
{
    public int Id { get; }
    public string Key { get; }
    public string Name { get; }
    public string StartingLevel { get; }
    public string TargetLevel { get; }
    public string LevelLine { get; }
    public string CurrentModule { get; }
    public double ProgressPercent { get; }
    public string ProgressLabel => $"{ProgressPercent:0}% изучено";
    public bool IsActive { get; }

    public string StatusLabel =>
        !IsActive ? "Приостановлено" :
        ProgressPercent > 0 ? "В процессе" : "Подготовлено";

    public DirectionCardViewModel(LearningDirection direction)
    {
        Id = direction.Id;
        Key = direction.Key;
        Name = direction.Name;
        StartingLevel = direction.StartingLevel;
        TargetLevel = direction.TargetLevel;
        CurrentModule = direction.CurrentModule;
        ProgressPercent = direction.ProgressPercent;
        IsActive = direction.IsActive;

        LevelLine = $"{StartingLevel} → {TargetLevel}";
    }
}