namespace BookManagementSystem.Models;

/// <summary>
/// Модел (entity) за книга.
///
/// Книгата участва в две връзки:
///  1) Много книги → един издател (Publisher / PublisherId).
///  2) Много книги ↔ много автори, през join таблицата BookAuthor.
/// </summary>
public class Book
{
    public int BookId { get; set; }

    public string Title { get; set; } = null!;

    // Жанрът е незадължителен.
    public string? Genre { get; set; }

    public DateTime PublishDate { get; set; }

    // --- Връзка към издател (страна "много" от 1 → Много) ---

    // Външен ключ. Държим го изрично като свойство (а не само navigation),
    // защото така е по-лесно да зададем PublisherId директно, без да зареждаме
    // целия Publisher обект от базата.
    public int PublisherId { get; set; }

    // Navigation към издателя. "= null!;" — EF ще го попълни при Include.
    public Publisher Publisher { get; set; } = null!;

    // --- Връзка към авторите (през join таблицата) ---
    public ICollection<BookAuthor> BookAuthors { get; set; } = new List<BookAuthor>();
}
