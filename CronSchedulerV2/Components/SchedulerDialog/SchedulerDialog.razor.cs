using CronSchedulerV2.Services;
using Microsoft.AspNetCore.Components;

namespace CronSchedulerV2.Components.SchedulerDialog;

public partial class SchedulerDialog : ComponentBase
{


    [Parameter]
    public bool IsVisible { get; set; }

    [Parameter]
    public EventCallback<bool> IsVisibleChanged { get; set; }

    [Parameter]
    public string CronExpression { get; set; } = string.Empty;

    [Parameter]
    public EventCallback<string> OnSave { get; set; }

    

    protected string CurrentCronExpression { get; set; } = string.Empty;

    protected override void OnParametersSet()
    {
        CurrentCronExpression = CronExpression;
    }

    protected void OnCronChanged(string cronExpression)
    {
        CurrentCronExpression = cronExpression;
    }

    protected async Task Cancel()
    {
        await IsVisibleChanged.InvokeAsync(false);
    }

    protected async Task Save()
    {
        await OnSave.InvokeAsync(CurrentCronExpression);

        await IsVisibleChanged.InvokeAsync(false);
    }
}