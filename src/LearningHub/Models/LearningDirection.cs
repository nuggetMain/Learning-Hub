namespace LearningHub.Models;

public sealed class LearningDirection
{
    public int Id { get; set; }
    public string Key { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string StartingLevel { get; set; } = string.Empty;
    public string TargetLevel { get; set; } = string.Empty;
    public double ProgressPercent { get; set; }
    public string CurrentModule { get; set; } = "Программа ещё не начата";
    public bool IsActive { get; set; } = true;
}
