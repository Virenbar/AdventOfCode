using System.Numerics;
using System.Text;
using AdventOfCode.Interfaces;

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

        /// <summary>
        /// Преобразует словарь с координатами и символами в строку (2D сетку).
        /// </summary>
        /// <param name="grid">Словарь с координатами и символами.</param>
        /// <param name="emptyChar">Символ для заполнения пустых мест (по умолчанию пробел).</param>
        public static string ToGridString<K>(this Dictionary<K, char> grid, char emptyChar = ' ') where K : IPoint
        {
            var lookup = new Dictionary<(int X, int Y), char>(grid.Count);
            int minX = int.MaxValue, maxX = int.MinValue;
            int minY = int.MaxValue, maxY = int.MinValue;

            foreach (var (Key, Value) in grid)
            {
                var X = Key.X; var Y = Key.Y;
                lookup[(X, Y)] = Value;

                if (X < minX) minX = X;
                if (X > maxX) maxX = X;
                if (Y < minY) minY = Y;
                if (Y > maxY) maxY = Y;
            }

            int width = maxX - minX + 1;
            int height = maxY - minY + 1;
            var SB = new StringBuilder(width * (height + 1));

            for (int x = minX; x <= maxX; x++)
            {
                for (int y = minY; y <= maxY; y++)
                {
                    if (lookup.TryGetValue((x, y), out char c)) { SB.Append(c); }
                    else { SB.Append(emptyChar); }
                }
                if (x != maxX) { SB.AppendLine(); }
            }

            return SB.ToString();
        }
    }
}