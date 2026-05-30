using CronExpressionDescriptor;
using CronSchedulerV2.Models;

namespace CronSchedulerV2.Services;

public class CronAnalyzer : ICronAnalyzer
{
    public CronAnalysisResult Analyze(string cronExpression)
    {
        try
        {
            string description =
                ExpressionDescriptor.GetDescription(cronExpression);

            return new CronAnalysisResult
            {
                Message = description
            };
        }
        catch
        {
            return new CronAnalysisResult
            {
                Message = "Invalid schedule"
            };
        }
    }
}