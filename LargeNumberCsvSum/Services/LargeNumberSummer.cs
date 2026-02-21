using System.Collections.Generic;
using System.Linq;

namespace LargeNumberCsvSum.Services
{
    public static class LargeNumberSummer
    {
        private const ulong MOD = 10_000_000_000; // 10^10

        public static string SumLastTenDigits(IEnumerable<string> numbers)
        {
            ulong sum = 0;

            foreach (var raw in numbers)
            {
                if (string.IsNullOrWhiteSpace(raw))
                    continue;

                // Clean: keep digits only
                var cleaned = new string(raw.Where(char.IsDigit).ToArray());

                if (cleaned.Length == 0)
                    continue;

                // Keep only LAST 10 digits (optimization)
                if (cleaned.Length > 10)
                    cleaned = cleaned.Substring(cleaned.Length - 10);

                // Safe to parse because <=10 digits fits in ulong
                ulong value = ulong.Parse(cleaned);

                // Modular addition -> prevents overflow
                sum = (sum + value) % MOD;
            }

            // Convert to string with left-padding to 10 digits
            return sum.ToString("D10");
        }
    }
}
