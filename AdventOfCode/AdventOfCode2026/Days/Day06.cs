using Graph = System.Collections.Generic.Dictionary<int, System.Collections.Generic.List<int>>;

namespace AdventOfCode2026.Days
{
    public class Day06() : TDay<List<string>, object>(6)
    {
        protected override object TestOneResult => 6L;
        protected override object TestTwoResult => null;

        protected override object CalculatePartOne(List<string> lights)
        {
            var airfield = new Airfield(lights);
            return airfield.FindCenter();
        }

        protected override object CalculatePartTwo(List<string> lights)
        {
            var airfield = new Airfield(lights);
            return airfield.FindCoordinates();
        }

        private class Airfield
        {
            private readonly Graph Lights = [];

            public Airfield(List<string> lights)
            {
                foreach (var line in lights)
                {
                    var parts = line.Split("-");
                    var L0 = parts[0];
                    var other = parts[1].Split(',');
                    foreach (var L in other)
                    {
                        AddLight(int.Parse(L0), int.Parse(L));
                        AddLight(int.Parse(L), int.Parse(L0));
                    }
                }
            }

            public long FindCenter()
            {
                var corners = Lights.Where(kvp => kvp.Value.Count == 2).Select(x => x.Key).ToArray();
                var distances = corners.Select(n => Distances(n)).ToArray();

                return Lights.Keys.Single(n =>
                    distances[0][n] == distances[1][n] &&
                    distances[1][n] == distances[2][n] &&
                    distances[2][n] == distances[3][n]
                );
            }

            public string FindCoordinates()
            {
                var map = new Dictionary<int, (int x, int y)> {
                    {1, (47, 30)},
                    {2, (29, 59)},
                    {3, (56, 35)}};

                foreach (var number in Lights.Keys.OrderBy(x => x))
                {
                    var distance = Distances(1)[number];
                    var candidates = Diamond(map[1], distance).ToHashSet();

                    foreach (var (label, coordinates) in map)
                    {
                        distance = Distances(label)[number];
                        candidates.IntersectWith(Diamond(coordinates, distance));
                        if (candidates.Count == 1)
                        {
                            map[number] = candidates.Single();
                            break;
                        }
                    }
                }

                return $"{map[2026].x},{map[2026].y}";
            }

            private static List<(int, int)> Diamond((int x, int y) center, int radius)
            {
                var result = new List<(int, int)>();
                if (radius == 0)
                {
                    result.Add(center);
                }
                for (var i = 0; i < radius; i++)
                {
                    result.Add((center.x + i, center.y - radius + i));
                    result.Add((center.x + radius - i, center.y + i));
                    result.Add((center.x - i, center.y + radius - i));
                    result.Add((center.x - radius + i, center.y - i));
                }
                return result;
            }

            private void AddLight(int L1, int L2)
            {
                if (!Lights.TryGetValue(L1, out List<int> value))
                {
                    value = [];
                    Lights.Add(L1, value);
                }
                value.Add(L2);
            }

            private Dictionary<int, int> Distances(int start)
            {
                var queue = new Queue<(int, int)>();
                queue.Enqueue((start, 0));

                var res = new Dictionary<int, int>();
                while (queue.Any())
                {
                    var (number, distance) = queue.Dequeue();
                    if (!res.ContainsKey(number))
                    {
                        res.Add(number, distance);
                        foreach (var target in Lights[number])
                        {
                            queue.Enqueue((target, distance + 1));
                        }
                    }
                }
                return res;
            }
        }
    }
}