using CronSchedulerV2.Models;

namespace CronSchedulerV2.Services;

public interface ICronExpressionBuilder
{
    string Build(CronBuilderState state);
}