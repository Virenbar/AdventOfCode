namespace AdventOfCode.Extensions
{
    public static class EnumerableExtensions
    {
        public static bool IsAllUnique(this IEnumerable<char> chars)
        {
            var Chars = new HashSet<char>();
            foreach (var Char in chars)
            {
                if (Chars.Contains(Char)) { return false; }
                else { Chars.Add(Char); }
            }
            return true;
        }

        public static IEnumerable<(T First, T Second)> Pairs<T>(this List<T> list)
        {
            var N = list.Count;
            var pairs = Enumerable.Range(0, N - 1)
                .SelectMany(i => Enumerable.Range(i + 1, N - (i + 1))
                    .Select(j => (list[i], list[j])));
            return pairs;
        }
    }
}