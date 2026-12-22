using System;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;

var students = new List<Student>
{
    new (1, "Олена", "КН-21", 92, true, "olena@uni.ua"),
    new (2, "Андрій", "КН-21", 85, true, "andriy@uni.ua"),
    new (3, "Марія", "КН-21", 78, false, "maria@uni.ua"),
    new (4, "Іван", "КН-22", 79, true, "ivan@uni.ua"),
    new (5, "Софія", "КН-22", 95, true, "sofia@uni.ua"),
    new (6, "Денис", "КН-22", 70, true, "denys@uni.ua"),
    new (7, "Катерина", "ІТ-21", 54, true, "kate@uni.ua"),
    new (8, "Артем", "ІТ-21", 82, true, "artem@uni.ua"),
    new (9, "Юлія", "ІТ-22", 81, false, "yulia@uni.ua"),
    new (10, "Олег", "ІТ-22", 74, true, "oleg@uni.ua"),
    new (11, "Наталія", "ІТ-22", 84, true, "olena@uni.ua"),
};

//Рівень A
//Фільтрація та сортування.
Console.WriteLine("Рівень A: активні студенти з Avg >= 80");

var ActiveStudents = students
    .Where(s => s.IsActive && s.Avg >= 80)
    .OrderByDescending(s => s.Avg)
    .ThenBy(s => s.Name)
    .Select(s => new { s.Name, s.Avg });

foreach (var x in ActiveStudents)
{
    Console.WriteLine($"{x.Name} — {x.Avg}");
}

//Рівень B
// Групування та агрегація за статистикою груп.
Console.WriteLine("\n Рівень B: статистика груп");

var groupStats = (from s in students
                  group s by s.Group into g
                  let avg = g.Average(x => x.Avg)
                  orderby avg descending
                  select new { Group = g.Key, Count = g.Count(), AvgGroup = avg })
                 .ToList();

foreach (var g in groupStats)
{
    Console.WriteLine($"{g.Group}: кількість {g.Count}, середній бал {g.AvgGroup:F2}");
}

//Рівень C
// Топові студенти по групах. Фільтр IsTop() застосовується до групування.
Console.WriteLine("\n Рівень C: топові студенти по групах");

var topByGroup = (from s in students.Where(s => s.IsTop())
                  group s by s.Group into g
                  select new { Group = g.Key, TopNames = g.Select(x => x.Name) })
                 .ToList();

foreach (var g in topByGroup)
{
    Console.WriteLine($"{g.Group}: {string.Join(", ", g.TopNames)}");
}

// Перевірка унікальності e-mail.
Console.WriteLine("\n Перевірка унікальності e-mail");

int uniqueEmails = students.DistinctBy(s => s.Email).Count();

Console.WriteLine($"Усього записів: {students.Count}, унікальних e-mail: {uniqueEmails}");

// Повторювані адреси: групи з більш ніж одним студентом.
var duplicateGroups = students
    .GroupBy(s => s.Email)
    .Where(g => g.Count() > 1);

foreach (var g in duplicateGroups)
{
    Console.WriteLine($"Дубль e-mail: {g.Key}");
}

//Типи і розширення

public record Student(int Id, string Name, string Group, int Avg, bool IsActive, string Email);

public static class StudentExtensions
{
    public static bool IsTop(this Student s) => s.Avg >= 90 && s.IsActive;
}