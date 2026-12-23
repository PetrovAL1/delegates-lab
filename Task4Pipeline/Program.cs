using System;

namespace Task4Pipeline;

public static class Program
{
    public static TResult[] Map<T, TResult>(T[] source, Func<T, TResult> transform)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(transform);

        var result = new TResult[source.Length];
        for (int i = 0; i < source.Length; i++)
        {
            result[i] = transform(source[i]);
        }
        return result;
    }

    public static T Reduce<T>(T[] source, T seed, Func<T, T, T> combiner)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(combiner);

        T acc = seed;
        foreach (T item in source)
        {
            acc = combiner(acc, item);
        }
        return acc;
    }

    public static Func<T, TResult> Compose<T, TMid, TResult>(
        Func<T, TMid> first,
        Func<TMid, TResult> second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);

        return x => second(first(x));
    }

    public static void Main()
    {
        int[] data = { 1, 2, 3, 4, 5 };
        int[] squares = Map(data, x => x * x);
        int sum = Reduce(squares, 0, (acc, x) => acc + x);
        Func<int, int> pipeline = Compose<int, int, int>(x => x + 1, x => x * 10);

        Console.WriteLine($"Квадраты: {string.Join(" ", squares)}");
        Console.WriteLine($"Сумма: {sum}");
        Console.WriteLine($"Конвейер: {pipeline(4)}");
    }
}