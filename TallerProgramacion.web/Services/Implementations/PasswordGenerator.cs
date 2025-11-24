using System.Security.Cryptography;
using System.Text;
using TallerProgramacion.web.Services.Abstractions;

namespace TallerProgramacion.web.Services.Implementations
{
    public class PasswordGenerator : IPasswordGenerator
    {
        private const string UpperChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        private const string LowerChars = "abcdefghijklmnopqrstuvwxyz";
        private const string DigitChars = "0123456789";
        private const string SymbolChars = "!@#$%^&*()-_=+[]{};:,.<>?";

        public string Generate(int length, bool upper, bool lower, bool digits, bool symbols)
        {
            if (length <= 0) return string.Empty;

            var pools = new List<string>();
            if (upper) pools.Add(UpperChars);
            if (lower) pools.Add(LowerChars);
            if (digits) pools.Add(DigitChars);
            if (symbols) pools.Add(SymbolChars);

            if (pools.Count == 0) throw new ArgumentException("Debe seleccionar al menos un tipo de carácter.");

            // Ensure at least one char of each selected type
            var result = new List<char>();

            foreach (var pool in pools)
            {
                result.Add(GetRandomCharFromPool(pool));
            }

            // Fill remaining using all selected pools combined
            var allChars = string.Concat(pools);
            for (int i = result.Count; i < length; i++)
            {
                result.Add(GetRandomCharFromPool(allChars));
            }

            // Shuffle result securely
            return ShuffleSecure(result).ToArrayString();
        }

        private char GetRandomCharFromPool(string pool)
        {
            var idx = GetRandomInt(0, pool.Length);
            return pool[idx];
        }

        private int GetRandomInt(int minInclusive, int maxExclusive)
        {
            // returns integer in [minInclusive, maxExclusive)
            var diff = (long)maxExclusive - minInclusive;
            var uint32Buffer = new byte[4];
            using (var rng = RandomNumberGenerator.Create())
            {
                while (true)
                {
                    rng.GetBytes(uint32Buffer);
                    var rand = BitConverter.ToUInt32(uint32Buffer, 0);
                    const long max = (1L << 32);
                    var remainder = max % diff;
                    if (rand < max - remainder)
                    {
                        return (int)(minInclusive + (rand % diff));
                    }
                }
            }
        }

        private IEnumerable<char> ShuffleSecure(List<char> input)
        {
            var array = input.ToArray();
            for (int i = array.Length - 1; i > 0; i--)
            {
                int j = GetRandomInt(0, i + 1);
                var tmp = array[i];
                array[i] = array[j];
                array[j] = tmp;
            }
            return array;
        }
    }

    // Helper extension to convert IEnumerable<char> -> string
    internal static class CharEnumerableExtensions
    {
        public static string ToArrayString(this IEnumerable<char> chars)
        {
            var sb = new StringBuilder();
            foreach (var c in chars) sb.Append(c);
            return sb.ToString();
        }
    }
}
