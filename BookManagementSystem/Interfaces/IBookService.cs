using BookManagementSystem.DTOs.Books;

namespace BookManagementSystem.Interfaces;

/// <summary>
/// Договор за услугата за книги.
/// </summary>
public interface IBookService
{
    Task<IReadOnlyList<BookReadDto>> GetAllAsync();
    Task<BookReadDto> GetByIdAsync(int id);
    Task<BookReadDto> CreateAsync(BookCreateDto dto);
    Task<BookReadDto> UpdateAsync(int id, BookUpdateDto dto);
    Task DeleteAsync(int id);

    // Изисквана заявка №1: всички книги от даден автор, с информация за издателя.
    Task<IReadOnlyList<BookReadDto>> GetBooksByAuthorAsync(int authorId);

    // Изисквана заявка №3: всички книги на конкретен издател.
    Task<IReadOnlyList<BookReadDto>> GetBooksByPublisherAsync(int publisherId);
}
