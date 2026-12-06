namespace AdventOfCode2026.Days
{
    public class Day05() : TDay<string>(5)
    {
        protected override long TestOneResult => 4268;
        protected override long TestTwoResult => 35332647;

        protected override long CalculatePartOne(string buttons)
        {
            var microwave = new Microwave(buttons);
            return microwave.CountSum();
        }

        protected override long CalculatePartTwo(string buttons)
        {
            var microwave = new Microwave(buttons);
            return microwave.CountSum(false);
        }

        private class Microwave
        {
            private readonly Dictionary<string, Func<int, int>> Buttons;

            public Microwave(string buttons)
            {
                var A = buttons.Split(' ');
                Buttons = A.ToDictionary(B => B, Parse);
            }

            public long CountSum(bool limit = true)
            {
                var numbers = new HashSet<int>([0]);
                int press = 0, count = 0;

                while ((press++ < 3 || !limit) && numbers.Count != count)
                {
                    count = numbers.Count;
                    var new_numbers = numbers.SelectMany(N => Buttons.Select(KV =>
                    {
                        var number = KV.Value(N);
                        return $"{number}".Length <= 4 ? number : N;
                    })).ToList();
                    new_numbers.ForEach(N => numbers.Add(N));
                }

                return numbers.Sum();
            }

            private static Func<int, int> Parse(string button)
            {
                var action = button[1..^1];
                Func<int, int> func = action switch
                {
                    [var D] => X => int.Parse(X == 0 ? $"{D}" : $"{X}{D}"),
                    ['*', var D] => X => X * int.Parse($"{D}"),
                    ['/', var D] => X => X / int.Parse($"{D}"),
                    [var D1, '-', '>', var D2] => X => int.Parse($"{X}".Replace(D1, D2)),
                    "oct" => X => X == 0 ? 0 : int.Parse(Convert.ToString(X, 8)),
                    "bksp" => X => $"{X}".Length == 1 ? 0 : int.Parse($"{X}"[..^1]),
                    _ => X => X
                };
                return func;
            }
        }
    }
}