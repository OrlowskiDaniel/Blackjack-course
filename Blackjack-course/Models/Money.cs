using System;
using System.Globalization;

namespace Blackjack_course
{
    // amounts of chips. They get very big in endless mode, so they are longs and shown short
    public static class Money
    {
        // nobody can own more than this, far below the limit of a long
        public const long Max = 100000000000000000;

        private static readonly string[] suffixes = { "K", "M", "B", "T", "Q" };

        // "$950", "$99999", "$123K", "$1.25M". Rounded down, so it never shows more than there is
        public static string Text(long amount)
        {
            if (amount < 0) return "-" + Text(-amount);
            if (amount < 100000) return "$" + amount;

            decimal value = amount;
            int suffix = -1;
            while (value >= 1000 && suffix < suffixes.Length - 1)
            {
                value /= 1000;
                suffix++;
            }
            int decimals = value >= 100 ? 0 : value >= 10 ? 1 : 2; // always three digits
            decimal step = (decimal)Math.Pow(10, decimals);
            return "$" + (Math.Floor(value * step) / step).ToString("0.##", CultureInfo.InvariantCulture) + suffixes[suffix];
        }
    }
}
