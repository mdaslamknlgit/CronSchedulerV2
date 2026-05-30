using CronSchedulerV2.Models;
using Microsoft.AspNetCore.Components;

namespace CronSchedulerV2.Components.CronField;

public partial class CronField : ComponentBase
{
    [Parameter]
    public string Title { get; set; } = string.Empty;

    [Parameter]
    public CronFieldState FieldState { get; set; } = new();

    [Parameter]
    public int MinimumValue { get; set; }

    [Parameter]
    public int MaximumValue { get; set; }

    [Parameter]
    public CronFieldType FieldType { get; set; }

    [Parameter]
    public EventCallback OnFieldChanged { get; set; }
    protected override void OnParametersSet()
    {
        if (!FieldState.IsSpecific)
        {
            return;
        }

        foreach (SelectableValue value in FieldState.AvailableValues)
        {
            value.IsSelected = false;
        }

        if (string.IsNullOrWhiteSpace(FieldState.SpecificValuesText))
        {
            return;
        }

        List<int> selectedValues =
            FieldState.SpecificValuesText
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(int.Parse)
                .ToList();

        foreach (SelectableValue value in FieldState.AvailableValues)
        {
            value.IsSelected =
                selectedValues.Contains(value.Value);
        }
    }
    protected async Task SetEveryMode()
    {
        ResetModes();
        FieldState.IsEvery = true;
        await OnFieldChanged.InvokeAsync();
    }

    protected async Task SetIntervalMode()
    {
        ResetModes();
        FieldState.IsInterval = true;
        await OnFieldChanged.InvokeAsync();
    }

    protected async Task SetSpecificMode()
    {
        ResetModes();
        FieldState.IsSpecific = true;
        await OnFieldChanged.InvokeAsync();
    }

    protected async Task SetRangeMode()
    {
        ResetModes();
        FieldState.IsRange = true;
        await OnFieldChanged.InvokeAsync();
    }

    protected async Task IntervalChanged(ChangeEventArgs args)
    {
        if (int.TryParse(args.Value?.ToString(), out int value))
        {
            FieldState.Interval = value;
        }

        await OnFieldChanged.InvokeAsync();
    }

    protected async Task StartChanged(ChangeEventArgs args)
    {
        if (int.TryParse(args.Value?.ToString(), out int value))
        {
            FieldState.StartValue = value;
        }

        await OnFieldChanged.InvokeAsync();
    }

    protected async Task EndChanged(ChangeEventArgs args)
    {
        if (int.TryParse(args.Value?.ToString(), out int value))
        {
            FieldState.EndValue = value;
        }

        await OnFieldChanged.InvokeAsync();
    }

    protected async Task ValueSelectionChanged(
        SelectableValue selectableValue,
        ChangeEventArgs args)
    {
        selectableValue.IsSelected =
            bool.TryParse(args.Value?.ToString(), out bool isSelected)
                ? isSelected
                : false;

        FieldState.SpecificValuesText = string.Join(
            ",",
            FieldState.AvailableValues
                .Where(item => item.IsSelected)
                .OrderBy(item => item.Value)
                .Select(item => item.Value));

        await OnFieldChanged.InvokeAsync();
    }

    private void ResetModes()
    {
        FieldState.IsEvery = false;
        FieldState.IsInterval = false;
        FieldState.IsSpecific = false;
        FieldState.IsRange = false;
    }
}