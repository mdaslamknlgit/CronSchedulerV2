namespace CronSchedulerV2.Models;

public class CronBuilderState
{
    public CronFieldState Seconds { get; set; } = new();

    public CronFieldState Minutes { get; set; } = new();

    public CronFieldState Hours { get; set; } = new();

    public CronFieldState Days { get; set; } = new();

    public DayFieldState DayField { get; set; } = new();

    public CronFieldState Months { get; set; } = new();

    public CronFieldState Years { get; set; } = new();

    public string CronExpression { get; set; } = string.Empty;
}