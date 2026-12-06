namespace AdventOfCode2026.Days
{
    public class Day02() : TDay<string>(2)
    {
        protected override long TestOneResult => 11;
        protected override long TestTwoResult => 33;
        protected override bool AlternativeTestTwo => true;

        protected override long CalculatePartOne(string program)
        {
            var robot = new Robot(program);
            return robot.CountDistance();
        }

        protected override long CalculatePartTwo(string program)
        {
            var robot = new Robot(program);
            robot.Rearange();
            return robot.CountDistance();
        }

        public class Robot(string program)
        {
            private static readonly LinkedList<char> Waypoints = new(['r', 'o', 'y', 'g', 'b', 'v']);
            private string Program = program;

            public void Rearange()
            {
                var first = Waypoints.First.Value;
                var ordered = Program.OrderByDescending(C => C == first);
                foreach (var point in Waypoints.Skip(1))
                {
                    ordered = ordered.ThenBy(C => C == point);
                }
                Program = string.Join("", ordered);
            }

            public long CountDistance()
            {
                long count = 0;
                var point = Waypoints.First;
                foreach (var color in Program)
                {
                    do
                    {
                        point = point.NextOrFirst();
                        count++;
                    } while (point.Value != color);
                }
                return count;
            }
        }
    }
}