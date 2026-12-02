using System.Numerics;

namespace AdventOfCode.Extensions
{
    public static class GenericExtensions
    {
        public static bool Between<T>(this T value, T min, T max) where T : IBinaryNumber<T>
        {
            if (min > max) { (min, max) = (max, min); }
            return min <= value && value <= max;
        }

        public static LinkedListNode<T> NextOrFirst<T>(this LinkedListNode<T> current)
        {
            return current.Next ?? current.List.First;
        }

        public static LinkedListNode<T> PreviousOrLast<T>(this LinkedListNode<T> current)
        {
            return current.Previous ?? current.List.Last;
        }

    }
}