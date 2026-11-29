using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace CustomEngineAgent.Tools;

internal static class WeatherPlugin
{
    [Description("Get sample weather for a given location. This is not a live forecast.")]
    public static string GetWeather([Description("The location to get the weather for."), Required] string location)
        => $"Sample weather for {location}: clear blue skies with a high of 10\u00b0C.";
}
