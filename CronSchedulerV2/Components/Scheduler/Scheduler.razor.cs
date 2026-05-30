using CronSchedulerV2.Models;
using CronSchedulerV2.Services;
using Microsoft.AspNetCore.Components;

namespace CronSchedulerV2.Components.Scheduler;

public partial class Scheduler : ComponentBase
{
    [Inject]
    protected ICronExpressionBuilder CronExpressionBuilder { get; set; } = default!;

    [Inject]
    protected ICronExpressionParser CronExpressionParser { get; set; } = default!;

    [Inject]
    protected ICronAnalyzer CronAnalyzer { get; set; } = default!;

    [Parameter]
    public string CronExpression { get; set; } = string.Empty;

    [Parameter]
    public EventCallback<string> CronExpressionChanged { get; set; }

    protected CronBuilderState CronBuilderState { get; set; } = new();

    protected CronTab SelectedTab { get; set; } = CronTab.Seconds;

    protected string HumanReadableExpression =>  CronAnalyzer.Analyze(GeneratedCronExpression).Message;

    protected override void OnParametersSet()
    {
        if (string.IsNullOrWhiteSpace(CronExpression))
        {
            return;
        }

        AdvancedCronChanged(CronExpression);
    }
    protected string AdvancedCronExpression { get; set; } = string.Empty;

    protected string GeneratedCronExpression =>
        CronExpressionBuilder.Build(CronBuilderState);

    protected override void OnInitialized()
    {
        CronBuilderState.Seconds.AvailableValues =
            Enumerable.Range(0, 60)
                .Select(value => new SelectableValue { Value = value })
                .ToList();

        CronBuilderState.Minutes.AvailableValues =
            Enumerable.Range(0, 60)
                .Select(value => new SelectableValue { Value = value })
                .ToList();

        CronBuilderState.Hours.AvailableValues =
            Enumerable.Range(0, 24)
                .Select(value => new SelectableValue { Value = value })
                .ToList();

        CronBuilderState.Months.AvailableValues =
            Enumerable.Range(1, 12)
                .Select(value => new SelectableValue { Value = value })
                .ToList();

        CronBuilderState.Years.AvailableValues =
            Enumerable.Range(DateTime.Now.Year, 20)
                .Select(value => new SelectableValue { Value = value })
                .ToList();
    }

    protected void SelectTab(CronTab tab)
    {
        SelectedTab = tab;
    }

    protected async Task RefreshScheduler()
    {
        await CronExpressionChanged.InvokeAsync(GeneratedCronExpression);

        StateHasChanged();
    }

    protected void UpdateDayExpression(string dayExpression)
    {
        CronBuilderState.Days.IsEvery = false;
        CronBuilderState.Days.IsInterval = false;
        CronBuilderState.Days.IsSpecific = false;
        CronBuilderState.Days.IsRange = false;

        if (dayExpression == "*")
        {
            CronBuilderState.Days.IsEvery = true;
        }
        else if (dayExpression.StartsWith("*/"))
        {
            CronBuilderState.Days.IsInterval = true;

            if (int.TryParse(dayExpression.Replace("*/", ""), out int interval))
            {
                CronBuilderState.Days.Interval = interval;
            }
        }
        else
        {
            CronBuilderState.Days.IsSpecific = true;
            CronBuilderState.Days.SpecificValuesText = dayExpression;
        }

        StateHasChanged();
    }

    protected void AdvancedCronChanged(string cronExpression)
    {
        AdvancedCronExpression = cronExpression;

        try
        {
            CronBuilderState parsedState =
                CronExpressionParser.Parse(cronExpression);

            CopyField(parsedState.Seconds, CronBuilderState.Seconds);
            CopyField(parsedState.Minutes, CronBuilderState.Minutes);
            CopyField(parsedState.Hours, CronBuilderState.Hours);
            CopyField(parsedState.Days, CronBuilderState.Days);
            CopyField(parsedState.Months, CronBuilderState.Months);
            CopyField(parsedState.Years, CronBuilderState.Years);
        }
        catch
        {
        }

        StateHasChanged();
    }

    private static void CopyField(
    CronFieldState source,
    CronFieldState target)
    {
        target.IsEvery = source.IsEvery;
        target.IsInterval = source.IsInterval;
        target.IsSpecific = source.IsSpecific;
        target.IsRange = source.IsRange;

        target.Interval = source.Interval;
        target.StartValue = source.StartValue;
        target.EndValue = source.EndValue;

        target.SpecificValuesText = source.SpecificValuesText;

        foreach (SelectableValue value in target.AvailableValues)
        {
            value.IsSelected = false;
        }

        if (!string.IsNullOrWhiteSpace(source.SpecificValuesText))
        {
            List<int> selectedValues =
                source.SpecificValuesText
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Where(item => int.TryParse(item, out _))
                    .Select(int.Parse)
                    .ToList();

            foreach (SelectableValue value in target.AvailableValues)
            {
                value.IsSelected =
                    selectedValues.Contains(value.Value);
            }
        }
    }
}