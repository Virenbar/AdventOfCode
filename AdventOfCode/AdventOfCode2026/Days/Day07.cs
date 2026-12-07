using System.Collections.ObjectModel;

namespace AdventOfCode2026.Days
{
    public class Day07() : StringDay(7)
    {
        protected override string TestOneResult => "10185,13797";
        protected override string TestTwoResult => null;

        protected override string CalculatePartOne(List<string> input)
        {
            var instructions = new LocationInstructions(input);
            return instructions.FindShovel();
        }

        protected override string CalculatePartTwo(List<string> input)
        {
            var instructions = new LocationInstructions2(input);
            return instructions.FindX();
        }

        private class LocationInstructions() : KeyedCollection<string, Location>
        {

            public LocationInstructions(List<string> input) : this()
            {
                var locations = input.Select(Parse);
                foreach (var location in locations)
                {
                    if (!Contains(location.Name)) { Add(location); }
                }
            }

            public string FindShovel()
            {
                var P = this["SHOVEL"].Point;
                return $"{P.X},{P.Y}";
            }

            protected override string GetKeyForItem(Location item) => item.Name;

            private Point Between(string L1, string L2)
            {
                var P1 = this[L1].Point;
                var P2 = this[L2].Point;
                return new Point((P1.X + P2.X) / 2, (P1.Y + P2.Y) / 2);
            }

            private Location Parse(string description)
            {
                var Aa = description.Split(" ");
                Location location = Aa switch
                {
                    [var N, "is", "at", var P] => new(N, () => new Point(P)),
                    [var N, "is", var R, "from", var L] => new(N, () => Relative(L, R)),
                    [var N, "is", "between", var L1, "and", var L2] => new(N, () => Between(L1, L2)),
                    _ => throw new NotImplementedException()
                };
                return location;
            }

            private Point Relative(string other, string R)
            {
                var PR = new Point(R);
                var P = this[other].Point;
                return new(P.X + PR.X, P.Y + PR.Y);
            }
        }

        [Obsolete("WIP")]
        private class LocationInstructions2()
        {

            public ILookup<string, Location> Lookup;

            public LocationInstructions2(List<string> input) : this()
            {
                var locks = input.Select(Parse2);
                Lookup = locks.SelectMany(L => L).ToLookup(L => L.Name);

                var l0 = input.Select(Parse2);
                var l2 = l0.Select(L => L.First());
                var l3 = l0.SelectMany(L => L.Skip(1));
                var l4 = l2.Concat(l3);

                Lookup = l4.ToLookup(L => L.Name);
            }

            public Location this[string name] => Lookup[name].First(L => L.Calculated);

            public string FindX()
            {
                List<Location> next;
                do
                {
                    next = Lookup.SelectMany(L => L).Where(L =>
                    !L.Calculated
                    && L.Dependencies.All(D => Lookup[D].Any(L => L.Calculated))
                    ).ToList();
                    next.ForEach(L => _ = L.Point);
                } while (next.Count > 0);

                var P = this["X"].Point;
                return $"{P.X},{P.Y}";
            }

            private List<Location> FromBetween(string name, string N1, string N2)
            {
                Location L0 = new(name, () =>
                {
                    var P1 = this[N1].Point;
                    var P2 = this[N2].Point;
                    return new Point((P1.X + P2.X) / 2, (P1.Y + P2.Y) / 2);
                })
                { Dependencies = [N1, N2] };
                Location L1 = new(N1, () =>
                {
                    var P0 = this[name].Point;
                    var P2 = this[N2].Point;
                    return new Point(P0.X * 2 - P2.X, P0.Y * 2 - P2.Y);
                })
                { Dependencies = [name, N2] };
                Location L2 = new(N2, () =>
                {
                    var P0 = this[name].Point;
                    var P1 = this[N1].Point;
                    return new Point(P0.X * 2 - P1.X, P0.Y * 2 - P1.Y);
                })
                { Dependencies = [name, N1] };
                return [L0, L1, L2];
            }

            private List<Location> FromRelative(string name, string other, string R)
            {
                var relation = new Point(R);
                Location L1 = new(name, () =>
                {
                    var P = this[other].Point;
                    return new(P.X + relation.X, P.Y + relation.Y);
                })
                { Dependencies = [other] };
                Location L2 = new(other, () =>
                {
                    var P = this[name].Point;
                    return new(P.X + -relation.X, P.Y + -relation.Y);
                })
                { Dependencies = [name] };
                return [L1, L2];
            }

            private List<Location> Parse2(string description)
            {
                var Aa = description.Split(" ");
                List<Location> location = Aa switch
                {

                    [var N, "is", "at", var P] => [new(N, new Point(P))],
                    [var N, "is", var R, "from", var L] => FromRelative(N, L, R),
                    [var N, "is", "between", var L1, "and", var L2] => FromBetween(N, L1, L2),
                    _ => throw new NotImplementedException()
                };
                return location;
            }
        }
        private record Location(string Name)
        {
            public Location(string name, Func<Point> point) : this(name)
            {
                lazy = new(point);
            }

            public Location(string name, Point point) : this(name)
            {
                this.point = point;
            }

            public string[] Dependencies { get; set; }
            public bool Calculated => point is not null || lazy.IsValueCreated;
            public Point Point => point ?? lazy.Value;
            private readonly Point point;
            private readonly Lazy<Point> lazy;

        }

        private record Point
        {
            public int X { get; protected set; }
            public int Y { get; protected set; }
            public Point(int x, int y)
            {
                X = x;
                Y = y;
            }

            public Point(string str)
            {
                var t = str.Split(",");
                X = int.Parse(t[0]);
                Y = int.Parse(t[1]);
            }
        }

    }
}