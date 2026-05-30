namespace CronSchedulerV2.Models;

public class DayFieldState
{
    public DayMode Mode { get; set; } = DayMode.EveryDay;

    public int EveryNDaysInterval { get; set; } = 1;

    public List<SelectableValue> SelectedDaysOfMonth { get; set; } = [];

    public List<SelectableValue> SelectedDaysOfWeek { get; set; } = [];

    public DayOfWeek LastDayOfWeekOfMonth { get; set; } = DayOfWeek.Sunday;

    public int DaysBeforeEndOfMonth { get; set; } = 1;

    public int NearestWeekdayDay { get; set; } = 1;

    public int NthOccurrence { get; set; } = 1;

    public DayOfWeek NthDayOfWeek { get; set; } = DayOfWeek.Sunday;
}