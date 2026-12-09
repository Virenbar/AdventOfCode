using System.Diagnostics;
using AdventOfCode.Interfaces;

namespace AdventOfCode
{
    public abstract class TDay(int day) : TDay<List<string>, long>(day)
    { }
    public abstract class StringDay(int day) : TDay<List<string>, string>(day)
    { }
    public abstract class StringDay<I>(int day) : TDay<I, string>(day)
    { }
    public abstract class TDay<I>(int day) : TDay<I, long>(day)
    { }

    public abstract class TDay<I, O>(int day) : IDay
    {
        protected I Input;
        private readonly Stopwatch SW = new();
        public int Day { get; private set; } = day;
        protected virtual bool AlternativeTestTwo => false;
        protected abstract O TestOneResult { get; }
        protected abstract O TestTwoResult { get; }

        public (string PartOne, string PartTwo) Solve()
        {
            LoadInput(InputType.Test);
            var T1 = TestOneResult is null || CalculatePartOne(Input).Equals(TestOneResult);
            if (AlternativeTestTwo) { LoadInput(InputType.TestA); }
            var T2 = TestTwoResult is null || CalculatePartTwo(Input).Equals(TestTwoResult);
            if (!(T1 && T2))
            {
                var P1 = T1 ? "passed" : "failed";
                var P2 = T2 ? "passed" : "failed";
                return ($"Test One: {P1}", $"Test Two: {P2}");
            }
            LoadInput(InputType.Normal);
            var A1 = SolvePart(CalculatePartOne);
            var A2 = SolvePart(CalculatePartTwo);
            return ($"Part One: {A1}", $"Part Two: {A2}");
        }

        protected abstract O CalculatePartOne(I input);

        protected abstract O CalculatePartTwo(I input);

        private static string TryRead(string FilePath)
        {
            if (File.Exists(FilePath)) { return File.ReadAllText(FilePath); }
            return "";
        }

        private string InputPath(InputType Type = InputType.Normal)
        {
            return Type switch
            {
                InputType.Normal => $"Input/day-{Day:00}.txt",
                InputType.Test => $"InputTest/day-{Day:00}.txt",
                InputType.TestA => $"InputTest/day-{Day:00}A.txt",
                _ => throw new ArgumentException("Invalid Type"),
            };
        }

        private void LoadInput(InputType type)
        {
            if (typeof(I) == typeof(string))
            {
                Input = (I)(object)TryRead(InputPath(type));
            }
            else if (typeof(I) == typeof(List<string>))
            {
                Input = (I)(object)TryRead(InputPath(type)).SplitToList();
            }
            else if (typeof(I) == typeof(List<int>))
            {
                Input = (I)(object)TryRead(InputPath(type)).SplitToList().ToIntList();
            }
        }

        private Result SolvePart(Func<I, O> Part)
        {
            SW.Restart();
            var answer = Part(Input).ToString();
            SW.Stop();
            return new(answer, SW.Elapsed);
        }

        private enum InputType
        {
            Normal,
            Test,
            TestA
        }
    }

    public record struct Result(string Answer, TimeSpan Time)
    {
        public override readonly string ToString() => $"{Answer} ({Time})";
    }
}