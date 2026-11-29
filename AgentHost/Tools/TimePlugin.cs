using System.ComponentModel;

namespace CustomEngineAgent.Tools;

internal static class TimePlugin
{
    [Description("Get the current date and time in UTC.")]
    public static DateTime Time() => DateTime.UtcNow;
}
