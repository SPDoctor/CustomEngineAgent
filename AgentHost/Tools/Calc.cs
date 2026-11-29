using System.ComponentModel;

namespace CustomEngineAgent.Tools;

internal static class CalcPlugin
{
    [Description("Add two numbers.")]
    public static double Add(
        [Description("The first number to add.")] double number1,
        [Description("The second number to add.")] double number2) => number1 + number2;

    [Description("Subtract one number from another number.")]
    public static double Subtract(
        [Description("The number to subtract from.")] double number1,
        [Description("The number to subtract.")] double number2) => number1 - number2;

    [Description("Multiply two numbers.")]
    public static double Multiply(
        [Description("The first number to multiply.")] double number1,
        [Description("The second number to multiply.")] double number2) => number1 * number2;

    [Description("Divide one number by another number.")]
    public static double Divide(
        [Description("The dividend.")] double number1,
        [Description("The divisor.")] double number2) => number1 / number2;

    [Description("Raise one number to the power of another number.")]
    public static double Power(
        [Description("The base.")] double number1,
        [Description("The exponent.")] double number2) => Math.Pow(number1, number2);

    [Description("Take the nth root of a number.")]
    public static double Root(
        [Description("The number of which to take the root.")] double number1,
        [Description("The degree of the root.")] double number2) => Math.Pow(number1, 1.0 / number2);

    [Description("Take the log of a number.")]
    public static double Log(
        [Description("The number to take the log of.")] double number1,
        [Description("The base of the log.")] double number2) => Math.Log(number1, number2);

    [Description("Round a number to the target number of decimal places.")]
    public static double Round(
        [Description("The number to round.")] double number1,
        [Description("The number of decimal places.")] double number2) => Math.Round(number1, (int)number2);

    [Description("Take the absolute value of a number.")]
    public static double Abs([Description("The input number.")] double number1) => Math.Abs(number1);

    [Description("Take the floor of a number.")]
    public static double Floor([Description("The input number.")] double number1) => Math.Floor(number1);

    [Description("Take the ceiling of a number.")]
    public static double Ceiling([Description("The input number.")] double number1) => Math.Ceiling(number1);

    [Description("Take the sine of a number.")]
    public static double Sin([Description("The angle in radians.")] double number1) => Math.Sin(number1);

    [Description("Take the cosine of a number.")]
    public static double Cos([Description("The angle in radians.")] double number1) => Math.Cos(number1);

    [Description("Take the tangent of a number.")]
    public static double Tan([Description("The angle in radians.")] double number1) => Math.Tan(number1);

    [Description("Take the arcsine of a number.")]
    public static double Asin([Description("The input number.")] double number1) => Math.Asin(number1);

    [Description("Take the arccosine of a number.")]
    public static double Acos([Description("The input number.")] double number1) => Math.Acos(number1);

    [Description("Take the arctangent of a number.")]
    public static double Atan([Description("The input number.")] double number1) => Math.Atan(number1);
}
