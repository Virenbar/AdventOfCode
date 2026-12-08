using System.Text.RegularExpressions;

namespace AdventOfCode2026.Days
{
    public partial class Day08() : StringDay<string>(8)
    {
        protected override string TestOneResult => "dceacbed";
        protected override string TestTwoResult => "edebcaac";

        protected override string CalculatePartOne(string input)
        {
            var algorithm = new PasswordAlgorithm(input);
            return algorithm.FindPassword();
        }

        protected override string CalculatePartTwo(string input)
        {
            var algorithm = new PasswordAlgorithm(input);
            return algorithm.FindPasswordSecure();
        }

        private partial class PasswordAlgorithm
        {
            private const long E = 100_000_000_000_000;
            private readonly int Length;
            private readonly string Seed;
            private readonly int Start;

            public PasswordAlgorithm(string input)
            {
                var match = Pattern().Match(input);
                Seed = match.Groups["seed"].Value;
                Start = int.Parse(match.Groups["start"].Value);
                Length = int.Parse(match.Groups["length"].Value);
            }

            public string FindPassword()
            {
                var password = Seed.ToArray();
                var step = 1;
                do
                {
                    var part = password.Skip(step - 1).Take(step).Reverse();
                    password = [.. password, .. part];
                    step++;
                } while (password.Length - Start < Length);

                return string.Join("", password.Skip(Start - 1).Take(Length));
            }

            public string FindPasswordSecure()
            {
                var start = Start + E;
                var password = string.Join("", Enumerable.Range(0, Length).Select(i => FindChar(Seed, start + i)));
                return password;
            }

            private static char FindChar(string seed, long position)
            {
                if (position <= seed.Length)
                {
                    return seed[(int)position - 1];
                }
                var round = (-1 + Math.Sqrt(1 + 4 * 2 * (position - seed.Length))) / 2;
                round = Math.Ceiling(round);

                var nextRoundStart = (1 + round) / 2 * round + seed.Length + 1;
                var roundStart = nextRoundStart - round;
                var indexWithinRound = position - roundStart;
                var firstCharacterComesFrom = (round - 1) * 2;
                var smallerPosition = firstCharacterComesFrom - indexWithinRound + 1;
                return FindChar(seed, (long)smallerPosition);

            }

            [GeneratedRegex(": (?<seed>\\w+).*: (?<start>\\d+).*: (?<length>\\d+)", RegexOptions.Singleline | RegexOptions.ExplicitCapture)]
            private static partial Regex Pattern();
        }
    }
}