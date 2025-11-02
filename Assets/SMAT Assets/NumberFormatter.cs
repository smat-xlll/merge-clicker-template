using System;
using System.Globalization;

public static class NumberFormatter
{
    public static readonly string ThousandSuffix = "тыс.";
    public static readonly string MillionSuffix = "млн.";
    public static readonly string BillionSuffix = "млрд.";
    public static readonly string TrillionSuffix = "трлн.";
    public static readonly string QuadrillionSuffix = "квдрлн.";

    private static readonly (double threshold, string suffix)[] suffixes = new[]
    {
        (1_000_000_000_000_000d, QuadrillionSuffix),
        (1_000_000_000_000d, TrillionSuffix),
        (1_000_000_000d, BillionSuffix),
        (1_000_000d, MillionSuffix),
        (1_000d, ThousandSuffix)
    };

    private static readonly CultureInfo culture = new CultureInfo("ru-RU");

    public static string FormatNumber(double value)
    {
        foreach (var (threshold, suffix) in suffixes)
        {
            if (Math.Abs(value) >= threshold)
            {
                double shortened = value / threshold;
                return shortened.ToString("0.##", culture) + " " + suffix;
            }
        }

        return value.ToString("0.##", culture);
    }

    // Extension method for int
    public static string ToShortMetric(this int inputNumber)
    {
        return FormatNumber(inputNumber);
    }

}