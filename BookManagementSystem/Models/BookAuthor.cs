namespace BookManagementSystem.Models;

/// <summary>
/// Join таблица за връзката Много-към-Много между Book и Author.
///
/// Композитният първичен ключ е (BookId, AuthorId) — така една и съща двойка
/// книга/автор не може да съществува два пъти. Ключът се конфигурира с Fluent API
/// в BookAuthorConfiguration.
///
/// Забележка: EF Core 8 може да управлява Many-to-Many и без изрична join класа
/// (само с колекции Book.Authors / Author.Books). Тук нарочно използваме изрична
/// класа, защото заданието го изисква и защото прави връзката разширяема
/// (напр. бихме добавили свойство Role или AddedOn тук).
/// </summary>
public class BookAuthor
{
    public int BookId { get; set; }
    public Book Book { get; set; } = null!;

    public int AuthorId { get; set; }
    public Author Author { get; set; } = null!;
}
