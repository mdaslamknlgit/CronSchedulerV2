using CronSchedulerV2.Models;

namespace CronSchedulerV2.Services;

public interface ICronAnalyzer
{
    CronAnalysisResult Analyze(string cronExpression);
}