using CronSchedulerV2.Models;

namespace CronSchedulerV2.Services;

public interface ICronExpressionParser
{
    CronBuilderState Parse(string cronExpression);
}