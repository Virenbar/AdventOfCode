namespace AdventOfCode.Extensions
{
    public static class InputExtensions
    {
        public static List<string> SplitBlocksToList(this string input) => [.. input.Split(["\r\n\r\n", "\r\r", "\n\n"], StringSplitOptions.None)];

        public static List<string> SplitToList(this string input) => [.. input.Split(["\r\n", "\r", "\n"], StringSplitOptions.None)];

        public static (List<string> ListOne, List<string> ListTwo) SplitToTwoList(this string input)
        {
            var I = input.Split(["\r\n\r\n", "\r\r", "\n\n"], StringSplitOptions.None);
            var P1 = I[0].SplitToList();
            var P2 = I[1].SplitToList();
            return (P1, P2);
        }

        public static List<int> ToIntList(this string input) => [.. input.Split(',').Select(int.Parse)];

        public static List<int> ToIntList(this List<string> input) => [.. input.Select(int.Parse)];

        public static List<long> ToLongList(this List<string> input) => [.. input.Select(long.Parse)];
    }
}