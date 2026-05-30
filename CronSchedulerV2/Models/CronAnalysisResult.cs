namespace CronSchedulerV2.Models;

public class CronAnalysisResult
{
    public bool IsSimpleCompatible { get; set; }

    public string Message { get; set; } = string.Empty;

    public SchedulerState SchedulerState { get; set; } = new();
}