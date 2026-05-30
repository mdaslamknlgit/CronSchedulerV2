using CronSchedulerV2.Models;

namespace CronSchedulerV2.Services;

public class CronExpressionBuilder : ICronExpressionBuilder
{
    public string Build(CronBuilderState state)
    {
        string seconds = BuildField(state.Seconds);
        string minutes = BuildField(state.Minutes);
        string hours = BuildField(state.Hours);
        string days = BuildField(state.Days);
        string months = BuildField(state.Months);
        string years = BuildField(state.Years);

        return $"{seconds} {minutes} {hours} {days} {months} {years}";
    }

    private static string BuildField(CronFieldState field)
    {
        if (field.IsEvery)
        {
            return "*";
        }

        if (field.IsInterval)
        {
            return $"*/{field.Interval}";
        }

        if (field.IsRange)
        {
            return $"{field.StartValue}-{field.EndValue}";
        }

        if (field.IsSpecific)
        {
            return string.IsNullOrWhiteSpace(field.SpecificValuesText)
                ? "*"
                : field.SpecificValuesText.Trim();
        }

        return "*";
    }
}