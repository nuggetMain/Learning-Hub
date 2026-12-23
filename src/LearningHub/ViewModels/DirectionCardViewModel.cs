using LearningHub.Models;

namespace LearningHub.ViewModels;

public sealed class DirectionCardViewModel
{
    public string Name { get; }
    public string LevelLine { get; }
    public double ProgressPercent { get; }
    public string ProgressLabel => $"{ProgressPercent:0}% изучено";
    public string StatusLabel => ProgressPercent > 0 ? "В процессе" : "Подготовлено";

    public DirectionCardViewModel(LearningDirection direction)
    {
        Name = direction.Name;
        LevelLine = $"{direction.StartingLevel}  →  {direction.TargetLevel}   ·   {direction.CurrentModule}";
        ProgressPercent = direction.ProgressPercent;
    }
}
