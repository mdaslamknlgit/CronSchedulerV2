namespace CronSchedulerV2.Models;

public enum DayMode
{
    EveryDay = 1,
    EveryNDays = 2,
    SpecificDayOfWeek = 3,
    SpecificDayOfMonth = 4,
    LastDayOfMonth = 5,
    LastWeekdayOfMonth = 6,
    LastDayOfWeekOfMonth = 7,
    DaysBeforeEndOfMonth = 8,
    NearestWeekday = 9,
    NthDayOfWeekOfMonth = 10
}