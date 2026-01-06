using System.Globalization;

namespace ExtensionMemberSample;

public static class DecimalExtensions
{
    extension(decimal decimalValue)
    {
        // 数値の桁数を取得します。
        public int Length
        {
            get => decimalValue.ToString().Length;
        }

        public string ToJPNYen()
        {
            // 日本円の通貨表記に変換します。
            return decimalValue.ToString("C", new CultureInfo("ja-JP"));
        }

        // 日本円表記の文字列を decimal 型の数値に変換します。
        public static decimal ParseJPNYen(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return 0m;
            }

            var normalized = input.Replace("\\", "")
                .Replace("円", "")
                .Replace(",", "")
                .Trim();
            return decimal.Parse(normalized);
        }
    }
}
