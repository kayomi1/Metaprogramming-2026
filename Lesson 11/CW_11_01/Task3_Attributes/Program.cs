using System;
using System.Reflection;

Console.OutputEncoding = System.Text.Encoding.UTF8;

var user = new User
{
    Name = "Іван",
    Email = "",          // обов'язкове, але порожнє → помилка
    Password = "qwe"     // коротше за MinLength → помилка (Рівень В)
};

Console.WriteLine("Рівень А/Б: валідація об'єкта User");
Demo.Validate(user);

// ---------- Типи ----------

/// <summary>Власний атрибут, що позначує обов'язкову властивість.</summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
public class RequiredAttribute : Attribute
{
    public int MinLength { get; set; }

    public RequiredAttribute() { }

    public RequiredAttribute(int minLength) => MinLength = minLength;
}

public class User
{
    [Required]
    public string Name { get; set; } = string.Empty;

    [Required(MinLength = 5)]
    public string Email { get; set; } = string.Empty;

    [Required(MinLength = 6)]
    public string Password { get; set; } = string.Empty;
}

public static class Demo
{
    /// <summary>
    /// Перевіряє обов'язкові властивості об'єкта через рефлексію (читання атрибутів у runtime).
    /// Якщо обов'язкове поле порожнє або коротше за MinLength — виводить повідомлення про помилку.
    /// </summary>
    public static void Validate(object obj)
    {
        var type = obj.GetType();
        bool hasError = false;

        foreach (var prop in type.GetProperties())
        {
            var required = prop.GetCustomAttribute<RequiredAttribute>();
            if (required is null) continue;

            var value = prop.GetValue(obj) as string ?? string.Empty;

            if (string.IsNullOrWhiteSpace(value))
            {
                Console.WriteLine($"  ПОМИЛКА: властивість '{prop.Name}' є обов'язковою, але порожня.");
                hasError = true;
            }
            else if (required.MinLength > 0 && value.Length < required.MinLength)
            {
                Console.WriteLine(
                    $"  ПОМИЛКА: властивість '{prop.Name}' занадто коротка (мінімум {required.MinLength} символів).");
                hasError = true;
            }
        }

        if (!hasError)
        {
            Console.WriteLine("  Усі обов'язкові властивості заповнені коректно.");
        }
    }
}
