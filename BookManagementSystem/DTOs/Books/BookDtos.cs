using BookManagementSystem.DTOs.Authors;

namespace BookManagementSystem.DTOs.Books;

/// <summary>
/// Общ договор за входните данни на книга.
/// Съдържа AuthorIds — списък с идентификатори на авторите. Така потребителят
/// подава само ID-та, а услугата сама създава/обновява редовете в join таблицата
/// BookAuthor. По този начин "BookAuthor се управлява автоматично", както изисква
/// заданието — потребителят никога не пипа join таблицата директно.
/// </summary>
public interface IBookInput
{
    string Title { get; }
    string? Genre { get; }
    DateTime PublishDate { get; }
    int PublisherId { get; }
    List<int> AuthorIds { get; }
}

/// <summary>DTO за създаване на книга.</summary>
public class BookCreateDto : IBookInput
{
    public string Title { get; set; } = null!;
    public string? Genre { get; set; }
    public DateTime PublishDate { get; set; }
    public int PublisherId { get; set; }
    public List<int> AuthorIds { get; set; } = new();
}

/// <summary>DTO за редакция на книга.</summary>
public class BookUpdateDto : IBookInput
{
    public string Title { get; set; } = null!;
    public string? Genre { get; set; }
    public DateTime PublishDate { get; set; }
    public int PublisherId { get; set; }
    public List<int> AuthorIds { get; set; } = new();
}

/// <summary>
/// DTO за четене на книга. Разгъваме връзките в удобен за потребителя вид:
/// името на издателя и пълните данни на авторите — без да излагаме entity класовете.
/// </summary>
public class BookReadDto
{
    public int BookId { get; set; }
    public string Title { get; set; } = null!;
    public string? Genre { get; set; }
    public DateTime PublishDate { get; set; }

    public int PublisherId { get; set; }
    public string? PublisherName { get; set; }

    public List<AuthorReadDto> Authors { get; set; } = new();
}
