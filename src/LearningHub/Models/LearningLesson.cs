namespace LearningHub.Models;

public enum LessonStatus { NotStarted, InProgress, Completed }

public sealed class LearningLesson
{
    public int Id { get; set; }
    public int LearningDirectionId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string ModuleTitle { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public LessonStatus Status { get; set; }
    public int EstimatedMinutes { get; set; } = 30;
    public double? LatestAssessmentScore { get; set; }
}
