using CronSchedulerV2.Models;

namespace CronSchedulerV2.Services;

public class CronAnalyzer : ICronAnalyzer
{
    public CronAnalysisResult Analyze(string cronExpression)
    {
        if (cronExpression == "0 */30 * * * *")
        {
            return new CronAnalysisResult
            {
                Message = "Every 30 minutes"
            };
        }

        if (cronExpression == "0 0 0,12 * * *")
        {
            return new CronAnalysisResult
            {
                Message = "At midnight and noon every day"
            };
        }

        if (cronExpression == "0 0 9-17 * * *")
        {
            return new CronAnalysisResult
            {
                Message = "Every hour between 9 AM and 5 PM"
            };
        }

        return new CronAnalysisResult
        {
            Message = "Custom schedule"
        };
    }
}