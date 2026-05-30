using Microsoft.AspNetCore.Components;

namespace CronSchedulerV2.Components.DayScheduler;

public partial class DayScheduler : ComponentBase
{
    [Parameter]
    public EventCallback<string> OnDayExpressionChanged { get; set; }

    protected string SelectedMode { get; set; } = "Every";

    protected int Interval { get; set; } = 1;

    protected List<int> SelectedDaysOfMonth { get; set; } = [];

    protected List<string> SelectedDaysOfWeek { get; set; } = [];

    protected string DayExpression { get; set; } = "*";

    protected bool IsEveryMode => SelectedMode == "Every";

    protected bool IsIntervalMode => SelectedMode == "Interval";

    protected bool IsMonthDaysMode => SelectedMode == "MonthDays";

    protected bool IsWeekDaysMode => SelectedMode == "WeekDays";

    protected async Task SetEveryMode()
    {
        SelectedMode = "Every";
        await UpdateDayExpression();
    }

    protected async Task SetIntervalMode()
    {
        SelectedMode = "Interval";
        await UpdateDayExpression();
    }

    protected async Task SetMonthDaysMode()
    {
        SelectedMode = "MonthDays";
        await UpdateDayExpression();
    }

    protected async Task SetWeekDaysMode()
    {
        SelectedMode = "WeekDays";
        await UpdateDayExpression();
    }

    protected async Task IntervalChanged(ChangeEventArgs args)
    {
        if (int.TryParse(args.Value?.ToString(), out int value))
        {
            Interval = value;
        }

        await UpdateDayExpression();
    }

    protected async Task ToggleDayOfMonth(int day)
    {
        if (SelectedDaysOfMonth.Contains(day))
        {
            SelectedDaysOfMonth.Remove(day);
        }
        else
        {
            SelectedDaysOfMonth.Add(day);
        }

        await UpdateDayExpression();
    }

    protected async Task ToggleWeekDay(string weekDay)
    {
        if (SelectedDaysOfWeek.Contains(weekDay))
        {
            SelectedDaysOfWeek.Remove(weekDay);
        }
        else
        {
            SelectedDaysOfWeek.Add(weekDay);
        }

        await UpdateDayExpression();
    }

    protected async Task UpdateDayExpression()
    {
        if (SelectedMode == "Every")
        {
            DayExpression = "*";
        }
        else if (SelectedMode == "Interval")
        {
            DayExpression = $"*/{Interval}";
        }
        else if (SelectedMode == "MonthDays")
        {
            DayExpression = SelectedDaysOfMonth.Count == 0
                ? "*"
                : string.Join(",", SelectedDaysOfMonth.OrderBy(day => day));
        }
        else if (SelectedMode == "WeekDays")
        {
            DayExpression = SelectedDaysOfWeek.Count == 0
                ? "*"
                : string.Join(",", SelectedDaysOfWeek);
        }

        await OnDayExpressionChanged.InvokeAsync(DayExpression);
    }
}