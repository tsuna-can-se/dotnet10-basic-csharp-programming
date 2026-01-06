using System.Globalization;

namespace ExtensionMethodSample;

public static class DecimalExtensions
{
    public static string ToJPNYen(this decimal decimalValue)
    {
        return decimalValue.ToString("C", new CultureInfo("ja-JP"));
    }
}
