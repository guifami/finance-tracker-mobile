using System.Globalization;

namespace FinanceTracker.Core;

/// <summary>Amounts in reais.</summary>
public static class Money
{
    public static CultureInfo Culture { get; } = CultureInfo.GetCultureInfo("pt-BR");

    public static string Format(decimal value) => value.ToString("C", Culture);

    /// <summary>For a field that the person can change.</summary>
    public static string ToField(decimal value) => value.ToString("0.00", Culture);

    /// <summary>Understands "1200", "1.200,50" and "1200.50", because some keyboards only have the point.</summary>
    public static bool TryParse(string text, out decimal value)
    {
        var trimmed = text.Trim();
        var point = trimmed.LastIndexOf('.');
        var pointIsDecimal = point >= 0
            && point == trimmed.IndexOf('.', StringComparison.Ordinal)
            && !trimmed.Contains(',', StringComparison.Ordinal)
            && trimmed.Length - point - 1 is 1 or 2;
        return decimal.TryParse(
            trimmed,
            NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands,
            pointIsDecimal ? CultureInfo.InvariantCulture : Culture,
            out value);
    }
}
