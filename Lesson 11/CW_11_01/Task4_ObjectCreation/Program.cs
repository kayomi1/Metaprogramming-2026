using System;
using System.Reflection;

Console.OutputEncoding = System.Text.Encoding.UTF8;

// Рівень A: створення екземпляра через Activator.CreateInstance
var product = (Product)Activator.CreateInstance(typeof(Product))!;
Console.WriteLine("Рівень A: створено Product через Activator.CreateInstance");

// Рівень Б: заповнення властивостей через PropertyInfo
var nameProp = typeof(Product).GetProperty("Name")!;
var priceProp = typeof(Product).GetProperty("Price")!;
nameProp.SetValue(product, "Laptop");
priceProp.SetValue(product, 15000m);
Console.WriteLine($"Рівень Б: {product.Name} — {product.Price}");

// Рівень В: CreateAndFill(Type t) для двох різних класів
Console.WriteLine("\nРівень В: CreateAndFill(Type t)");
Demo.CreateAndFill(typeof(Product));
Demo.CreateAndFill(typeof(Category));

// ---------- Типи ----------

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
}

public class Category
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
}

public static class Demo
{
    /// <summary>
    /// Створює об'єкт будь-якого типу та заповнює усі рядкові властивості тестовим значенням "DemoValue".
    /// Демонструє динамічне створення об'єкта і установку властивостей у runtime (Рівень В).
    /// </summary>
    public static void CreateAndFill(Type t)
    {
        var instance = Activator.CreateInstance(t);
        if (instance is null) return;

        foreach (var prop in t.GetProperties())
        {
            if (prop.PropertyType == typeof(string) && prop.CanWrite)
            {
                prop.SetValue(instance, "DemoValue");
            }
        }

        Console.WriteLine($"  Заповнено об'єкт типу {t.Name}:");
        foreach (var prop in t.GetProperties())
        {
            if (prop.PropertyType == typeof(string))
            {
                Console.WriteLine($"    {prop.Name} = {prop.GetValue(instance)}");
            }
        }
    }
}
