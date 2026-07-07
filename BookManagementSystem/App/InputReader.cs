using System.Globalization;

namespace BookManagementSystem.App;

/// <summary>
/// Помощни методи за четене на вход от конзолата.
///
/// Държим ги отделно от менюто (Single Responsibility): тук е само „как се чете и
/// проверява един ред от клавиатурата", а самата логика на менюто е в ConsoleMenu.
/// Всеки метод сам се грижи за невалиден вход, така че менюто остава чисто.
/// </summary>
public static class InputReader
{
    /// <summary>Чете задължителен текст — повтаря, докато не се въведе нещо.</summary>
    public static string ReadRequired(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine()?.Trim();
            if (!string.IsNullOrWhiteSpace(input))
                return input;
            Console.WriteLine("  Полето е задължително. Опитайте отново.");
        }
    }

    /// <summary>Чете незадължителен текст — празен ред връща null.</summary>
    public static string? ReadOptional(string prompt)
    {
        Console.Write(prompt);
        var input = Console.ReadLine()?.Trim();
        return string.IsNullOrWhiteSpace(input) ? null : input;
    }

    /// <summary>Чете цяло число — повтаря при невалиден вход.</summary>
    public static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out var value))
                return value;
            Console.WriteLine("  Въведете валидно цяло число.");
        }
    }

    /// <summary>Чете задължителна дата във формат ГГГГ-ММ-ДД.</summary>
    public static DateTime ReadDate(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (TryParseDate(Console.ReadLine(), out var date))
                return date;
            Console.WriteLine("  Въведете валидна дата във формат ГГГГ-ММ-ДД (напр. 2010-05-01).");
        }
    }

    /// <summary>Чете незадължителна дата — празен ред връща null.</summary>
    public static DateTime? ReadOptionalDate(string prompt)
    {
        Console.Write(prompt);
        var input = Console.ReadLine()?.Trim();
        if (string.IsNullOrWhiteSpace(input))
            return null;
        if (TryParseDate(input, out var date))
            return date;
        Console.WriteLine("  Невалидна дата — оставям полето празно.");
        return null;
    }

    /// <summary>
    /// Чете списък от цели числа, разделени със запетая или интервал.
    /// Използва се за ID-тата на авторите при въвеждане на книга.
    /// </summary>
    public static List<int> ReadIntList(string prompt)
    {
        Console.Write(prompt);
        var input = Console.ReadLine();
        var result = new List<int>();
        if (string.IsNullOrWhiteSpace(input))
            return result;

        var parts = input.Split(new[] { ',', ' ', ';' }, StringSplitOptions.RemoveEmptyEntries);
        foreach (var part in parts)
            if (int.TryParse(part, out var id))
                result.Add(id);
        return result;
    }

    // Опитва два формата: строго ГГГГ-ММ-ДД, после по-свободен разбор.
    private static bool TryParseDate(string? input, out DateTime date)
    {
        input = input?.Trim();
        return DateTime.TryParseExact(input, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                   DateTimeStyles.None, out date)
            || DateTime.TryParse(input, CultureInfo.InvariantCulture, DateTimeStyles.None, out date);
    }
}
