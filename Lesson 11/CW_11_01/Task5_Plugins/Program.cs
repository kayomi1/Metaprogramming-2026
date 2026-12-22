using System;
using System.Linq;
using System.Reflection;

Console.OutputEncoding = System.Text.Encoding.UTF8;

// Рівень Б: знайти усі класи, що реалізують IPlugin, і виконати Execute()
var types = Assembly.GetExecutingAssembly().GetTypes();
var pluginTypes = types
    .Where(t => typeof(IPlugin).IsAssignableFrom(t) && t.IsClass && !t.IsAbstract)
    .ToList();

Console.WriteLine("Рівень А/Б: плагіни (IPlugin)");
foreach (var pluginType in pluginTypes)
{
    var plugin = (IPlugin)Activator.CreateInstance(pluginType)!;

    // Рівень В: опис плагіна з атрибута [PluginInfo]
    var info = pluginType.GetCustomAttribute<PluginInfoAttribute>();
    string desc = info?.Description ?? "(без опису)";
    Console.WriteLine($"  [{pluginType.Name}] {desc}");
    plugin.Execute();
}

// ---------- Типи ----------

public interface IPlugin
{
    void Execute();
}

/// <summary>Атрибут з описом плагіна.</summary>
[AttributeUsage(AttributeTargets.Class)]
public class PluginInfoAttribute : Attribute
{
    public string Description { get; }
    public PluginInfoAttribute(string description) => Description = description;
}

[PluginInfo("Привітальний плагін")]
public class HelloPlugin : IPlugin
{
    public void Execute() => Console.WriteLine("    HelloPlugin: Привіт, світ!");
}

[PluginInfo("Плагін поточного часу")]
public class TimePlugin : IPlugin
{
    public void Execute() => Console.WriteLine($"    TimePlugin: зараз {DateTime.Now:HH:mm:ss}");
}

[PluginInfo("Інформаційний плагін")]
public class InfoPlugin : IPlugin
{
    public void Execute() => Console.WriteLine("    InfoPlugin: версія 1.0, середовище .NET");
}
