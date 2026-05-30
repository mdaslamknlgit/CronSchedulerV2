using Microsoft.AspNetCore.Components;

namespace CronSchedulerV2.Components.Pages
{
    public partial class SchedulerDialogTest : ComponentBase
    {
        protected bool IsSchedulerVisible { get; set; }

        protected string SelectedCronExpression { get; set; } = string.Empty;

        protected SchedulerItem? SelectedItem { get; set; }

        protected List<SchedulerItem> SchedulerItems { get; set; } =
        [
            new()
            {
                Id=1,
                Name = "Interface 1",
                CronExpression = "0 0 0,12 * * *"
            },
            new()
            {
                Id=2,
                Name = "Interface 2",
                CronExpression = "0 */30 * * * *"
            },
            new()
            {
                Id=3,
                Name = "Interface 3",
                CronExpression = "0 0 9-17 * * *"
            }
        ];

        protected void OpenScheduler(SchedulerItem item)
        {
            SelectedItem = item;
            SelectedCronExpression = item.CronExpression;
            IsSchedulerVisible = true;
        }

        protected Task SaveCronExpression(string cronExpression)
        {
            if (SelectedItem is not null)
            {
                SelectedItem.CronExpression = cronExpression;
            }

            IsSchedulerVisible = false;
            StateHasChanged();

            return Task.CompletedTask;
        }

        protected class SchedulerItem
        {
            public int Id { get; set; } = 0;
            public string Name { get; set; } = string.Empty;

            public string CronExpression { get; set; } = string.Empty;
        }
    }
}