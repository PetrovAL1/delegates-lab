using System;
using System.Collections.Generic;

namespace Task3Notifications;

public delegate string Formatter(string text);

public static class Formatters
{
    public static string Prefix(string text) => "[LOG] " + text;
    public static string ToUpper(string text) => text.ToUpperInvariant();
    public static string WithLength(string text) => $"{text} ({text.Length})";
}

public static class Program
{
    public static string[] RunAll(Formatter? pipeline, string text)
    {
        if (pipeline is null)
        {
            return Array.Empty<string>();
        }

        var results = new List<string>();
        foreach (Delegate item in pipeline.GetInvocationList())
        {
            var formatter = (Formatter)item;
            results.Add(formatter(text));
        }
        return results.ToArray();
    }

    public static void Main()
    {
        Formatter pipeline = Formatters.Prefix;
        pipeline += Formatters.ToUpper;
        pipeline += Formatters.WithLength;

        Console.WriteLine($"Прямой вызов: {pipeline("delegates")}");

        Console.WriteLine("RunAll:");
        foreach (var line in RunAll(pipeline, "delegates"))
        {
            Console.WriteLine(line);
        }

        pipeline -= Formatters.ToUpper;

        Console.WriteLine("После удаления ToUpper:");
        foreach (var line in RunAll(pipeline, "delegates"))
        {
            Console.WriteLine(line);
        }
    }
}