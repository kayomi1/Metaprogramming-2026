using System;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("Рівень A: один ToList на межі");

var items = Enumerable.Range(1, 20)
    .Select(i => new Item(i, i % 3, i * 7 % 11))
    .ToList();

// Наївний варіант: проміжні ToList() на кожному кроці
var naiveStep1 = items.Where(x => x.Value % 2 == 0).ToList();
var naiveStep2 = naiveStep1.OrderBy(x => x.Value).ToList();
var naiveResult = naiveStep2.Select(x => x.Id).ToList();
Console.WriteLine($"Наївний: елементів {naiveResult.Count}, Count() > 0: {naiveResult.Count() > 0}");

// Оптимізований варіант: один конвеєр, одна матеріалізація на межі, Any() замість Count() > 0
var optimizedResult = items
    .Where(x => x.Value % 2 == 0)
    .OrderBy(x => x.Value)
    .Select(x => x.Id)
    .ToList();
Console.WriteLine($"Оптимізований: елементів {optimizedResult.Count}, Any(): {optimizedResult.Any()}");
Console.WriteLine($"Результати однакові: {naiveResult.SequenceEqual(optimizedResult)}");

// Типи

public record Item(int Id, int Group, int Value);