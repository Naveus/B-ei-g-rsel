using System.Globalization;

namespace RecyclingTracker.Core.Data;

internal static class DbValue
{
    private const string DateFormat = "yyyy-MM-dd";
    private const decimal GramsPerKilogram = 1000m;

    public static string? FromDate(DateOnly? date) => date?.ToString(DateFormat, CultureInfo.InvariantCulture);

    public static DateOnly ToDate(string value) =>
        DateOnly.ParseExact(value, DateFormat, CultureInfo.InvariantCulture);

    public static long ToGrams(decimal kilograms) =>
        (long)Math.Round(kilograms * GramsPerKilogram, MidpointRounding.AwayFromZero);

    public static decimal ToKilograms(long grams) => grams / GramsPerKilogram;
}
