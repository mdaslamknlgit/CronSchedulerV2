namespace CronSchedulerV2.Models;

public class SchedulerState
{
    public SchedulerMode Mode { get; set; } = SchedulerMode.Simple;

    public FrequencyType FrequencyType { get; set; } = FrequencyType.Minute;

    public string CronExpression { get; set; } = string.Empty;

    public int MinuteInterval { get; set; } = 5;

    public int Minute { get; set; }

    public int Hour { get; set; }

    public int DayOfMonth { get; set; } = 1;

    public DayOfWeek DayOfWeek { get; set; } = DayOfWeek.Monday;
}