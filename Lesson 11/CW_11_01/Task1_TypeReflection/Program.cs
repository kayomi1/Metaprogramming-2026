using System;
using System.Reflection;

Console.OutputEncoding = System.Text.Encoding.UTF8;

// ---------- Завдання 1. Аналіз структури типу ----------
var student = new Student { Name = "Іван Петренко", Age = 20, Group = "КІ-31" };

// Рівень A: виведемо усі властивості і їхні типи через рефлексію
Console.WriteLine("Рівень A: властивості класу Student");
foreach (var prop in typeof(Student).GetProperties())
{
    Console.WriteLine($"  {prop.Name} — {prop.PropertyType.Name}");
}

// Рівень Б: метод PrintInfo() та список усіх методів через MethodInfo (включаючи успадковані від Object)
Console.WriteLine("\nРівень Б: методи класу Student");
student.PrintInfo();

// Рівень В: загальна структура будь-якого об'єкта
Console.WriteLine("\nРівень В: структура об'єкта student");
Demo.PrintStructure(student);

// ---------- Типи ----------

public class Student
{
    public string Name { get; set; } = string.Empty;
    public int Age { get; set; }
    public string Group { get; set; } = string.Empty;

    public void PrintInfo()
    {
        Console.WriteLine($"  Студент: {Name}, вік {Age}, група {Group}");
        Console.WriteLine("  Усі методи класу (включаючи успадковані від Object):");
        foreach (var method in typeof(Student).GetMethods())
        {
            Console.WriteLine($"    - {method.Name} ({method.ReturnType.Name})");
        }
    }
}

public static class Demo
{
    /// <summary>
    /// Виводить структуру об'єкта: назву класу, кількість полів, властивостей, методів, тип базового класу.
    /// Демонструє рефлексію над об'єктом у runtime (Рівень В).
    /// </summary>
    public static void PrintStructure(object obj)
    {
        var type = obj.GetType();
        Console.WriteLine($"  Клас: {type.Name}");
        Console.WriteLine($"  Поля: {type.GetFields().Length}");
        Console.WriteLine($"  Властивості: {type.GetProperties().Length}");
        Console.WriteLine($"  Методи: {type.GetMethods().Length}");
        Console.WriteLine($"  Базовий клас: {type.BaseType?.Name ?? "немає"}");
    }
}
