using AdventOfCode2026.Days;

namespace AdventOfCode2026
{
    internal static class Program
    {
        private static void Main()
        {
            IDay Day = new Day01();
            var (PartOne, PartTwo) = Day.Solve();
            Console.WriteLine(PartOne);
            Console.WriteLine(PartTwo);
        }
    }
}