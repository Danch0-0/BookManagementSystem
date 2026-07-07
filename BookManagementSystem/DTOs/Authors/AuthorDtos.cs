namespace BookManagementSystem.DTOs.Authors;

/// <summary>Общ договор за входните данни на автор (за Create и Update).</summary>
public interface IAuthorInput
{
    string FirstName { get; }
    string LastName { get; }
    DateTime? DateOfBirth { get; }
    string Biography { get; }
}

/// <summary>DTO за създаване на автор.</summary>
public class AuthorCreateDto : IAuthorInput
{
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public DateTime? DateOfBirth { get; set; }
    public string Biography { get; set; } = null!;
}

/// <summary>DTO за редакция на автор.</summary>
public class AuthorUpdateDto : IAuthorInput
{
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public DateTime? DateOfBirth { get; set; }
    public string Biography { get; set; } = null!;
}

/// <summary>DTO за четене на автор.</summary>
public class AuthorReadDto
{
    public int AuthorId { get; set; }
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public DateTime? DateOfBirth { get; set; }
    public string Biography { get; set; } = null!;
}
