using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Busylight;

namespace CustomEngineAgent.Tools;

internal static class LightPlugin
{
    private static readonly object deviceLock = new();
    private static SDK? sdk;

    [Description("Turn on the Busylight attached to the agent host with the required colour.")]
    public static string LightOn(
        [Description("The percentage red colour (from 0 to 100)."), Required] int red,
        [Description("The percentage green colour (from 0 to 100)."), Required] int green,
        [Description("The percentage blue colour (from 0 to 100)."), Required] int blue)
    {
        ValidateColour(red, green, blue);
        // The SDK expects red, blue, green rather than RGB.
        return Send(device => device.Light(red, blue, green), "The Busylight was set to the requested colour.");
    }

    [Description("Turn off the Busylight attached to the agent host.")]
    public static string LightOff() =>
        Send(device => device.Light(0, 0, 0), "The Busylight was turned off.");

    [Description("Make the Busylight attached to the agent host flash.")]
    public static string LightFlash(
        [Description("The percentage red colour (from 0 to 100)."), Required] int red,
        [Description("The percentage green colour (from 0 to 100)."), Required] int green,
        [Description("The percentage blue colour (from 0 to 100)."), Required] int blue,
        [Description("The on time in tenths of a second (from 0 to 255).")] int onTime = 2,
        [Description("The off time in tenths of a second (from 0 to 255).")] int offTime = 2)
    {
        ValidateColour(red, green, blue);
        ArgumentOutOfRangeException.ThrowIfNegative(onTime);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(onTime, 255);
        ArgumentOutOfRangeException.ThrowIfNegative(offTime);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(offTime, 255);
        return Send(device => device.Blink(red, blue, green, onTime, offTime), "The Busylight was set to flash.");
    }

    private static void ValidateColour(int red, int green, int blue)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(red);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(red, 100);
        ArgumentOutOfRangeException.ThrowIfNegative(green);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(green, 100);
        ArgumentOutOfRangeException.ThrowIfNegative(blue);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(blue, 100);
    }

    private static string Send(Action<SDK> command, string result)
    {
        if (!OperatingSystem.IsWindows())
        {
            return "The Busylight tools require a Windows agent host.";
        }

        lock (deviceLock)
        {
            sdk ??= new SDK(true);
            if (!sdk.IsLightSupported)
            {
                return "No compatible Busylight is attached to the agent host.";
            }

            command(sdk);
            return result;
        }
    }
}
