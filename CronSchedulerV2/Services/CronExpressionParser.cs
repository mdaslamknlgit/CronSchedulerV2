using CronSchedulerV2.Models;

namespace CronSchedulerV2.Services;

public class CronExpressionParser : ICronExpressionParser
{
    public CronBuilderState Parse(string cronExpression)
    {
        if (string.IsNullOrWhiteSpace(cronExpression))
        {
            throw new ArgumentException(
                "Cron expression cannot be empty.");
        }

        string[] fields = cronExpression.Split(
            ' ',
            StringSplitOptions.RemoveEmptyEntries);

        if (fields.Length != 6)
        {
            throw new ArgumentException(
                "Cron expression must contain exactly 6 fields.");
        }

        CronBuilderState state = new();

        ParseField(state.Seconds, fields[0]);
        ParseField(state.Minutes, fields[1]);
        ParseField(state.Hours, fields[2]);
        ParseField(state.Days, fields[3]);
        ParseField(state.Months, fields[4]);
        ParseField(state.Years, fields[5]);

        return state;
    }

    private static void ParseField(CronFieldState field, string value)
    {
        field.IsEvery = false;
        field.IsInterval = false;
        field.IsRange = false;
        field.IsSpecific = false;

        if (value == "*")
        {
            field.IsEvery = true;
            return;
        }

        if (value.StartsWith("*/"))
        {
            field.IsInterval = true;

            if (int.TryParse(
                value.Replace("*/", ""),
                out int interval))
            {
                field.Interval = interval;
            }

            return;
        }

        if (value.Contains('-'))
        {
            string[] parts = value.Split('-');

            field.IsRange = true;
            field.StartValue = int.Parse(parts[0]);
            field.EndValue = int.Parse(parts[1]);

            return;
        }

        field.IsSpecific = true;
        field.SpecificValuesText = value;
    }
}