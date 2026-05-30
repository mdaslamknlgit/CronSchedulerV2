namespace CronSchedulerV2.Models;

public class CronFieldState
{
    public bool IsEvery { get; set; } = true;

    public bool IsInterval { get; set; }

    public bool IsSpecific { get; set; }

    public bool IsRange { get; set; }

    public int Interval { get; set; } = 1;

    public int StartValue { get; set; }

    public int EndValue { get; set; }

    public string SpecificValuesText { get; set; } = string.Empty;

    public List<SelectableValue> AvailableValues { get; set; } = [];
}