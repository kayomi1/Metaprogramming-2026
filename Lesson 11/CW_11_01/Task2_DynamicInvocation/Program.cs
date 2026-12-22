using System;
using System.Reflection;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

var math = new MathOperations();

// Рівень A: виклик Add через MethodInfo.Invoke()
Console.WriteLine("Рівень A: динамічний виклик Add(10, 20)");
var addMethod = typeof(MathOperations).GetMethod("Add");
var resultA = addMethod?.Invoke(math, new object?[] { 10, 20 });
Console.WriteLine($"  Add(10, 20) = {resultA}");

// Кеш методів у словнику Dictionary<string, MethodInfo> (Рівень C)
var methodCache = new Dictionary<string, MethodInfo>(StringComparer.OrdinalIgnoreCase);
foreach (var m in typeof(MathOperations).GetMethods(
             BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
{
    methodCache[m.Name] = m;
}

// Рівень Б: читання імені методу з клавіатури та динамічний виклик
Console.WriteLine("\nРівень Б: введіть ім'я методу (Add / Sub / Mul / Div):");
string? name = Console.ReadLine();

if (!string.IsNullOrWhiteSpace(name) && methodCache.TryGetValue(name.Trim(), out var method))
{
    object? res = method.Invoke(math, new object?[] { 5, 10 });
    Console.WriteLine($"  {name.Trim()}(5, 10) = {res}");
}
else
{
    // Рівень В: невірне ім'я методу — вивести усі доступні методи класу
    Console.WriteLine("\nРівень В: невірне ім'я методу. Доступні методи MathOperations:");
    foreach (var m in typeof(MathOperations).GetMethods(
                 BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
    {
        var pars = string.Join(", ", m.GetParameters().Select(p => $"{p.ParameterType.Name} {p.Name}"));
        Console.WriteLine($"  {m.Name}({pars}) -> {m.ReturnType.Name}");
    }
}

// ---------- Типи ----------

public class MathOperations
{
    public int Add(int a, int b) => a + b;
    public int Sub(int a, int b) => a - b;
    public int Mul(int a, int b) => a * b;
    public double Div(int a, int b) => b == 0 ? double.NaN : (double)a / b;
}
