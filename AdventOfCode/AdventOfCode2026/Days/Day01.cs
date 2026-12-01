using AdventOfCode.Generic;

namespace AdventOfCode2026.Days
{
    public partial class Day01 : TDay<List<int>>
    {
        public Day01() : base(1) { }

        protected override long TestOneResult => 186276;
        protected override long TestTwoResult => 193050;

        protected override long CalculatePartOne(List<int> ids)
        {
            var D = new DefaultDictionary<int, int>();
            ids.ForEach(x => { D[x]++; });
            return Myltiply(D.OrderByDescending(KV => KV.Value));
        }

        protected override long CalculatePartTwo(List<int> ids)
        {
            var D = new DefaultDictionary<int, int>();
            ids.ForEach(x => { D[x]++; });
            return Myltiply(D.OrderBy(KV => KV.Value));
        }

        private static long Myltiply(IEnumerable<KeyValuePair<int, int>> list)
        {
            return list.Take(3).Aggregate(1, (A, KV) => A * KV.Key);
        }
    }
}