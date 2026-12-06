namespace AdventOfCode2026.Days
{
    /// <summary>
    /// 16 16 16 16 16 16 16 16 16 16 16 16 16 16 16 16
    /// </summary>
    public class Day04() : TDay(4)
    {
        protected override bool AlternativeTestTwo => true;
        protected override long TestOneResult => 16;
        protected override long TestTwoResult => 16;

        protected override long CalculatePartOne(List<string> codes)
        {
            var analyzer = new Analyzer(codes);
            return analyzer.Count();
        }

        protected override long CalculatePartTwo(List<string> codes)
        {
            var analyzer = new Analyzer([string.Join("", codes)]);
            return analyzer.Count();
        }

        private class Analyzer(List<string> barcodes)
        {
            private readonly List<string> Barcodes = barcodes;

            public long Count() => Barcodes.Sum(C => FindInstruction(C).Length);

            public long CountDebug()
            {
                return Barcodes.Sum(C =>
                {
                    var P = FindInstruction(C);
                    Console.WriteLine($"{C}: {P}({P.Length})");
                    return P.Length;
                });
            }

            public long CountParallel() => Barcodes.AsParallel().Sum(C => FindInstruction(C).Length);

            private static List<char> Distinct(IEnumerable<char> code) => [.. code.Where(C => C != '?' && C != default).Distinct()];

            private static string FindInstruction(string barcode)
            {
                var length = Math.Max(Distinct(barcode).Count, 1);
                //if (code.Length == length) { return code; }

                var instruction = "";
                do
                {
                    var pattern = new List<char>(length);
                    var subcodes = barcode.Chunk(length).ToList();
                    //if (subcodes.Count == 1) { return code; }

                    for (int i = 0; i < length; i++)
                    {
                        var c = Distinct(subcodes.Select(S => S.ElementAtOrDefault(i)));
                        if (c.Count == 0) { c.Add('-'); }
                        if (c.Count != 1) { break; }

                        pattern.Insert(i, c.First());
                    }
                    instruction = string.Join("", pattern);
                } while (instruction.Length != length++ && length <= barcode.Length);

                return instruction;
            }
        }
    }
}