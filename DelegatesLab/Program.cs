using System;
using System.Collections.Generic;

namespace DelegatesLab;

public sealed class Employee
{
    public string Name { get; init; } = "";
    public int Salary { get; init; }
    public string Describe() => $"{Name}: {Salary}";
}

public static class Program
{
    public static void Main()
    {
        var employees = new List<Employee>
        {
            new() { Name = "Анна", Salary = 120000 },
            new() { Name = "Борис", Salary = 95000 },
            new() { Name = "Вера", Salary = 140000 }
        };

        Action<Employee> print = e => Console.WriteLine(e.Describe());
        employees.ForEach(print);

        Employee? rich = employees.Find(e => e.Salary > 110000);
        Console.WriteLine(rich is null ? "Не найден" : $"Найден: {rich.Describe()}");

        Func<string> describeFirst = employees[0].Describe;
        Console.WriteLine(describeFirst());
    }
}