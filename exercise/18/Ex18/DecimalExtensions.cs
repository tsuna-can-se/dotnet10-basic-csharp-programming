using System.Globalization;

namespace Ex18;

public static class DecimalExtensions
{
    extension(decimal value)
    {
        public string ToJPNYen()
        {
            return value.ToString("C", new CultureInfo("ja-JP"));
        }
    }
}
