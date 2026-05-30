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

    protected async Task Cancel()
    {
        await IsVisibleChanged.InvokeAsync(false);
    }

    protected async Task Save()
    {
        await OnSave.InvokeAsync(CronExpression);
        await IsVisibleChanged.InvokeAsync(false);
    }
}