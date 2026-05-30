using CronSchedulerV2.Models;

namespace CronSchedulerV2.Services;

public class CronAnalyzer : ICronAnalyzer
{
    public CronAnalysisResult Analyze(string cronExpression)
    {
        return new CronAnalysisResult();
    }
}