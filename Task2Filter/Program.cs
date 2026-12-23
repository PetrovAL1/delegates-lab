using System;
using System.Collections.Generic;

namespace Task2Filter;

public static class Program
{
    public static int[] Filter(int[] source, Predicate<int> predicate)
    {
        var result = new List<int>();
        foreach (var item in source)
        {
            if (predicate(item))
            {
                result.Add(item);
            }
        }
        return result.ToArray();
    }

    private static void Print(string label, int[] values)
    {
        Console.WriteLine($"{label}: {string.Join(", ", values)}");
    }

    public static void Main()
    {
        int[] data = { -4, -1, 0, 3, 7, 8, 12 };

        Print("Положительные", Filter(data, x => x > 0));
        Print("Чётные", Filter(data, x => x % 2 == 0));
        Print("Больше 5", Filter(data, x => x > 5));
    }
}