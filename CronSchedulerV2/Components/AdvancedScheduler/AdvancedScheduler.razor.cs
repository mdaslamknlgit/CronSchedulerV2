using Microsoft.AspNetCore.Components;

namespace CronSchedulerV2.Components.AdvancedScheduler;

public partial class AdvancedScheduler : ComponentBase
{
    [Parameter]
    public string CronExpression { get; set; } = string.Empty;

    [Parameter]
    public EventCallback<string> CronExpressionChanged { get; set; }

    protected async Task CronChanged(ChangeEventArgs args)
    {
        CronExpression = args.Value?.ToString() ?? string.Empty;

        await CronExpressionChanged.InvokeAsync(CronExpression);
    }
}