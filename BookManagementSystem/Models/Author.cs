namespace BookManagementSystem.Models;

/// <summary>
/// Модел (entity) за автор.
///
/// Връзката "автор ↔ книга" е Много-към-Много и минава през join таблицата
/// BookAuthor. Затова тук навигацията НЕ е директно към Book, а към BookAuthor.
/// Това е изрично изискване на заданието (explicit join entity) и е полезно, ако
/// някога решим да добавим допълнителни данни към самата връзка (напр. роля на
/// автора: главен автор, съавтор, преводач).
/// </summary>
public class Author
{
    public int AuthorId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    // Датата на раждане е незадължителна.
    public DateTime? DateOfBirth { get; set; }

    // Задължителна според заданието (валидацията гарантира, че не е празна).
    public string Biography { get; set; } = null!;

    // Navigation към join таблицата: един автор участва в много BookAuthor записа.
    public ICollection<BookAuthor> BookAuthors { get; set; } = new List<BookAuthor>();
}
