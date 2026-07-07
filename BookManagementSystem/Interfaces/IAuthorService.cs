using BookManagementSystem.DTOs.Authors;

namespace BookManagementSystem.Interfaces;

/// <summary>
/// Договор за услугата за автори.
/// </summary>
public interface IAuthorService
{
    Task<IReadOnlyList<AuthorReadDto>> GetAllAsync();
    Task<AuthorReadDto> GetByIdAsync(int id);
    Task<AuthorReadDto> CreateAsync(AuthorCreateDto dto);
    Task<AuthorReadDto> UpdateAsync(int id, AuthorUpdateDto dto);
    Task DeleteAsync(int id);

    // Изисквана заявка №2: всички автори на избрана книга.
    Task<IReadOnlyList<AuthorReadDto>> GetAuthorsOfBookAsync(int bookId);
}
