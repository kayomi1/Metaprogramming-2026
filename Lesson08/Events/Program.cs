using System;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;

//Рівень A: три види обробників на одну подію
Console.WriteLine("Рівень A");

var broker = new MessageBroker();
broker.NewMessage += Handlers.PrintNamed;                                    // іменований метод
broker.NewMessage += delegate (string msg) { Console.WriteLine($"[Anon] {msg}"); }; // анонімний метод
broker.NewMessage += msg => Console.WriteLine($"[Lambda] {msg}");           // лямбда
broker.Publish("Перше повідомлення");

// Рівень B: лямбда зі збереженим посиланням і відпискою
Console.WriteLine("\n Рівень B");

var broker2 = new MessageBroker();
int calls = 0;
Notifier counterHandler = null!;
counterHandler = msg =>
{
    calls++;
    Console.WriteLine($"[Counter {calls}] {msg}");
    if (calls == 5)
    {
        // Посилання збережено, тому можна відписатися саме цією лямбдою
        broker2.NewMessage -= counterHandler;
        Console.WriteLine("Відписано після 5 спрацювань.");
    }
};
broker2.NewMessage += counterHandler;

for (int i = 1; i <= 7; i++)
{
    broker2.Publish($"повідомлення {i}");
}
Console.WriteLine($"Всього викликів обробника: {calls}");

//Рівень C: SafeInvoke
Console.WriteLine("\n Рівень C: SafeInvoke");

var broker3 = new MessageBroker();
broker3.NewMessage += msg => Console.WriteLine($"[OK-1] {msg}");
broker3.NewMessage += msg =>
{
    if (msg == "error")
        throw new InvalidOperationException("обробник 2 не зміг обробити повідомлення");
    Console.WriteLine($"[OK-2] {msg}");
};
broker3.NewMessage += msg => Console.WriteLine($"[OK-3] {msg}");

broker3.PublishSafe("normal");
Console.WriteLine("---");
broker3.PublishSafe("error");       // збій другого обробника не зупиняє третій
Console.WriteLine("---");

try
{
    broker3.Publish("error");       // звичайний виклик: після збою ланцюжок переривається
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Звичайний виклик перервано: {ex.Message}");
}

// Типи

// 1. Делегат
public delegate void Notifier(string message);

// Події
public class MessageBroker
{
    public void Publish(string text) => NewMessage?.Invoke(text);

    public event Notifier? NewMessage;

    public void PublishSafe(string text) => NewMessage.SafeInvoke(text);
}

public static class Handlers
{
    public static void PrintNamed(string msg) => Console.WriteLine($"[Named] {msg}");
}

// Метод розширення для безпечного виклику обробників.
public static class NotifierExtensions
{
    public static void SafeInvoke(this Notifier? handler, string msg)
    {
        if (handler is null) return;

        foreach (Notifier single in handler.GetInvocationList())
        {
            try
            {
                single(msg);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[LOG] Помилка в обробнику: {ex.Message}");
            }
        }
    }
}