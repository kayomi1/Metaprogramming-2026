using System;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;

string? text = "  Привіт,   світе!  Світ   чудовий.\n  перше, друге,  третє.   ";

Console.WriteLine(" Рівень A ");

// Нормалізація → слова → унікальні → сортування за Ordinal
var sorted = text.NormalizeSpaces()
                 .Words()
                 .Distinct()
                 .OrderBy(w => w, StringComparer.Ordinal)
                 .ToList();

Console.WriteLine(string.Join(" | ", sorted));

// Методи розширення

public static class TextExtensions
{
    private static readonly char[] WhitespaceChars = { ' ', '\t', '\n', '\r' };
    private static readonly char[] WordSeparators = { ' ', '\t', '\n', '\r', ',', '.', '!', '?', ';', ':' };

    // Заміна null на порожній рядок
    public static string OrEmpty(this string? s) => s ?? string.Empty;

    // Стискає кількість пробілів до одного
    public static string NormalizeSpaces(this string? s) =>
        string.Join(' ', s.OrEmpty().Split(WhitespaceChars, StringSplitOptions.RemoveEmptyEntries));

    // Слова в нижньому регістрі
    public static IEnumerable<string> Words(this string? s) =>
        s.OrEmpty()
         .Split(WordSeparators, StringSplitOptions.RemoveEmptyEntries)
         .Select(w => w.ToLowerInvariant());
}