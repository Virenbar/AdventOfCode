namespace AdventOfCode2026.Days
{
    public class Day03() : TDay(3)
    {
        protected override bool AlternativeTestTwo => true;
        protected override long TestOneResult => 5;
        protected override long TestTwoResult => 196;

        protected override long CalculatePartOne(List<string> map)
        {
            var TM = new TreeMap(map);
            return TM.CountSquares();
        }

        protected override long CalculatePartTwo(List<string> map)
        {
            var TM = new TreeMap(map);
            return TM.CountSquares(true);
        }

        private class TreeMap
        {
            private readonly HashSet<Tree> Map = [];
            private readonly int MaxDistance;

            public TreeMap(List<string> map)
            {
                MaxDistance = map.Count;
                for (int x = 0; x < map.Count; x++)
                {
                    for (int y = 0; y < map[x].Length; y++)
                    {
                        if (map[x][y] == '#') { Map.Add(new(x, y)); }
                    }
                }
            }

            public long CountSquares(bool rotate = false)
            {
                var count = 0;
                foreach (var tree in Map)
                {
                    for (int i = 1; i < MaxDistance; i++)
                    {
                        count += CountSquares(tree, i, rotate);
                    }
                }
                return count;
            }

            private int CountSquares(Tree tree, int distance, bool rotate)
            {
                var count = 0;
                var (x, y) = tree;
                for (int offset = 0; offset < distance; offset++)
                {
                    if (Map.Contains(new(x + (distance - offset), y - offset)) &&
                        Map.Contains(new(x + offset, y + (distance - offset))) &&
                        Map.Contains(new(x + distance, y + (distance - offset * 2)))
                    ) { count++; }
                    if (!rotate) { break; }
                }
                return count;
            }

        }
        private record struct Tree(int X, int Y);
    }
}