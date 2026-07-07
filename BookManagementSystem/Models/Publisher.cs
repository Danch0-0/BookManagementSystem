namespace BookManagementSystem.Models;

/// <summary>
/// Модел (entity) за издател.
///
/// Защо съществува: това е чист "домейн" клас, който описва как изглежда един
/// издател в базата. Тук НЕ слагаме атрибути за валидация или конфигурация на
/// базата — правилата за таблицата отиват в отделен конфигурационен клас
/// (PublisherConfiguration). Така спазваме Single Responsibility Principle:
/// моделът само описва данните, а не как се пазят.
/// </summary>
public class Publisher
{
    // Първичен ключ. По конвенция на EF Core свойство с име "<Клас>Id" или "Id"
    // автоматично се разпознава като PK, но ние ще го зададем и изрично чрез Fluent API.
    public int PublisherId { get; set; }

    // Задължително поле. Използваме "= null!;" защото имаме включени nullable
    // reference types: казваме на компилатора "това няма да е null по време на
    // изпълнение" (EF го попълва), за да не ни предупреждава.
    public string Name { get; set; } = null!;

    // Адресът е незадължителен, затова е "string?" (може да е null).
    public string? Address { get; set; }

    // Navigation property: един издател има много книги.
    // Това е връзката 1 → Много. Инициализираме колекцията, за да избегнем
    // NullReferenceException, ако добавяме книги преди зареждане от базата.
    public ICollection<Book> Books { get; set; } = new List<Book>();
}
