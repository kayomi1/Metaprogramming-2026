using System;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;

List<Product> products = new()
{
    new Product(1, "Harry Potter", "Books", 35.50m, true),
    new Product(2, "Dune", "Books", 22.00m, true),
    new Product(3, "Sapiens", "Books", 18.90m, false),
    new Product(4, "Keyboard", "Electronics", 45.00m, true),
    new Product(5, "The Programmer", "Books", 40.00m, true),
    new Product(6, "Mouse", "Electronics", 15.00m, true),
    new Product(7, "Notebook", "Stationary", 5.50m, true),
    new Product(8, "Atomic Habits", "Books", 14.00m, true),
    new Product(9, "Headphones", "Electronics", 89.00m, true),
    new Product(10, "Old Atlas", "Books", 12.00m, false),
};

decimal min = 15m;
decimal max = 40m;

Console.WriteLine("Рівень A: Func");

// Func: активні книги з ціною в діапазоні [min, max]
Func<Product, bool> budgetBooks = p =>
    p.IsActive && p.Category == "Books" && p.Price >= min && p.Price <= max;

var projected = products
    .Where(budgetBooks)
    .OrderByDescending(p => p.Price)
    .ThenByDescending(p => p.Name)
    .Select(p => new { p.Id, p.Name, p.Price })
    .ToList();

foreach (var item in projected)
{
    Console.WriteLine($"#{item.Id} {item.Name} — {item.Price:F2}");
}

//Типи

public record Product(int Id, string Name, string Category, decimal Price, bool IsActive);