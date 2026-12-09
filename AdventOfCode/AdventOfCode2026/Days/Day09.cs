using AdventOfCode.Interfaces;

namespace AdventOfCode2026.Days
{
    public class Day09() : TDay(9)
    {
        protected override long TestOneResult => 1853455;
        protected override long TestTwoResult => 0;

        protected override long CalculatePartOne(List<string> board)
        {
            var mainboard = new Mainboard(board);
            mainboard.Deduce();
            return mainboard.CountTime();
        }

        protected override long CalculatePartTwo(List<string> _)
        {
            return 0;
        }

        private class Mainboard : Dictionary<Point, char>
        {
            private readonly Dictionary<char, Trace> ByChar;
            private readonly Dictionary<Side, Trace> BySide;
            private readonly List<(int DX, int DY, Side Side)> Offsets;
            private readonly List<Trace> Traces = [];

            public Mainboard(List<string> board)
            {
                Offsets = [(1, 0, Side.North), (0, 1, Side.West), (-1, 0, Side.South), (0, -1, Side.East)];
                Traces.Add(new('#', 0, Side.None));
                Traces.Add(new('.', 0, Side.All));
                Traces.Add(new('|', 2, Side.Vertical));
                Traces.Add(new('-', 3, Side.Horizontal));
                Traces.Add(new('F', 5, Side.BottomRight));
                Traces.Add(new('7', 7, Side.BottomLeft));
                Traces.Add(new('L', 11, Side.TopRight));
                Traces.Add(new('J', 13, Side.TopLeft));
                ByChar = Traces.ToDictionary(T => T.Tile, T => T);
                BySide = Traces.ToDictionary(T => T.Sides, T => T);

                for (int x = 0; x < board.Count; x++)
                {
                    for (int y = 0; y < board[x].Length; y++)
                    {
                        Add(new(x, y), board[x][y]);
                    }
                }
                Print();
            }

            public long CountTime() => this.Sum(KV => (long)(1 + 1 * KV.Key.X + 1000 * KV.Key.Y) * ByChar[KV.Value].Time);

            public void Deduce()
            {
                while (true)
                {
                    var tiles = this.Where(KV => KV.Value == '.')
                        .Select(KV => (KV.Key, Sides: AvailableSides(KV.Key)))
                        .Where(T => T.Sides.Count == 2)
                        .ToList();
                    if (tiles.Count == 0) { break; }
                    foreach (var (Key, Sides) in tiles)
                    {
                        var side = (Sides[0] | Sides[1]);
                        if (side != Side.Vertical && side != Side.Horizontal)
                        {
                            side = Side.All & ~side;
                        }
                        var tile = BySide[side].Tile;
                        this[Key] = tile;
                    }
                    // Print();
                }
                Print();
            }

            private List<Side> AvailableSides(Point trace)
            {
                var offsets = Offsets.Select(O => (O.Side, Tile: TryGet(new Point(trace.X + O.DX, trace.Y + O.DY))))
                    .Where(C => C != default);

                var sides = offsets.Where(O => Sides(O.Tile).HasFlag(O.Side));
                var tiles = sides.Where(O => O.Tile != '.');

                if (tiles.Count() == 2) { sides = tiles; }

                return [.. sides.Select(O => O.Side)];
            }

            private void Print()
            {
                Console.Clear();
                var grid = this.ToGridString();
                Console.WriteLine(grid);
                Thread.Sleep(500);
            }

            private Side Sides(char tile) => ByChar.TryGetValue(tile, out var trace) ? trace.Sides : Side.None;

            private char TryGet(Point point) => TryGetValue(point, out var tile) ? tile : default;

            private record Trace(char Tile, int Time, Side Sides);

            [Flags]
            private enum Side
            {
                None = 0,
                North = 1,
                East = 2,
                South = 4,
                West = 8,
                Vertical = North | South,
                Horizontal = East | West,
                TopLeft = North | West,
                TopRight = North | East,
                BottomLeft = South | West,
                BottomRight = South | East,
                All = North | East | South | West
            }

        }
        private record struct Point(int X, int Y) : IPoint;
    }
}