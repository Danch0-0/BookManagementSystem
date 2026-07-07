using AutoMapper;
using BookManagementSystem.Data;
using BookManagementSystem.DTOs.Books;
using BookManagementSystem.Exceptions;
using BookManagementSystem.Interfaces;
using BookManagementSystem.Models;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace BookManagementSystem.Services;

/// <summary>
/// Бизнес логиката за книги. Тук се крие управлението на връзките с авторите
/// (join таблицата BookAuthor) — потребителят подава само списък AuthorIds, а
/// услугата се грижи за създаването/обновяването на редовете.
/// </summary>
public class BookService : IBookService
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;
    private readonly IValidator<IBookInput> _validator;

    public BookService(
        AppDbContext db,
        IMapper mapper,
        IValidator<IBookInput> validator)
    {
        _db = db;
        _mapper = mapper;
        _validator = validator;
    }

    /// <summary>
    /// Помощен метод: базова заявка за четене на книги с включени (eager loaded)
    /// издател и автори. Централизираме Include-ите, за да не ги повтаряме
    /// във всеки метод (DRY).
    /// </summary>
    private IQueryable<Book> ReadQuery()
        => _db.Books
              .AsNoTracking()
              .Include(b => b.Publisher)                     // издателят
              .Include(b => b.BookAuthors)                   // join редовете...
                  .ThenInclude(ba => ba.Author);             // ...и авторите зад тях

    public async Task<IReadOnlyList<BookReadDto>> GetAllAsync()
    {
        var books = await ReadQuery()
            .OrderBy(b => b.Title)
            .ToListAsync();

        return _mapper.Map<List<BookReadDto>>(books);
    }

    public async Task<BookReadDto> GetByIdAsync(int id)
    {
        var book = await ReadQuery().FirstOrDefaultAsync(b => b.BookId == id)
            ?? throw NotFoundException.For("Книга", id);

        return _mapper.Map<BookReadDto>(book);
    }

    public async Task<BookReadDto> CreateAsync(BookCreateDto dto)
    {
        await _validator.ValidateAndThrowAsync(dto);

        // Проверяваме, че издателят и авторите наистина съществуват, преди запис.
        await EnsurePublisherExistsAsync(dto.PublisherId);
        var authorIds = await GetValidatedAuthorIdsAsync(dto.AuthorIds);

        var book = _mapper.Map<Book>(dto);

        // Изграждаме join редовете от подадените ID-та. Задаваме само AuthorId —
        // BookId ще се попълни автоматично след запис (EF свързва навигацията).
        book.BookAuthors = authorIds
            .Select(authorId => new BookAuthor { AuthorId = authorId })
            .ToList();

        _db.Books.Add(book);
        await _db.SaveChangesAsync();

        // Връщаме напълно заредения запис (с издател и автори) чрез отделна заявка.
        return await GetByIdAsync(book.BookId);
    }

    public async Task<BookReadDto> UpdateAsync(int id, BookUpdateDto dto)
    {
        await _validator.ValidateAndThrowAsync(dto);

        // Зареждаме книгата ЗАЕДНО с текущите ѝ връзки (следени от EF), за да ги обновим.
        var book = await _db.Books
            .Include(b => b.BookAuthors)
            .FirstOrDefaultAsync(b => b.BookId == id)
            ?? throw NotFoundException.For("Книга", id);

        await EnsurePublisherExistsAsync(dto.PublisherId);
        var newAuthorIds = await GetValidatedAuthorIdsAsync(dto.AuthorIds);

        // Обновяваме скаларните полета (Title, Genre, PublishDate, PublisherId).
        // BookAuthors се игнорира от мапинга — обработваме го ръчно по-долу.
        _mapper.Map(dto, book);

        // Синхронизираме авторите чрез "разлика" (diff), а НЕ с Clear()+добавяне.
        // Причина: ако автор остане и в двата списъка, изтриване + повторно добавяне
        // на същия композитен ключ би накарало EF да следи два записа с еднакъв ключ
        // и да хвърли грешка. Затова махаме само премахнатите и добавяме само новите.
        var currentIds = book.BookAuthors.Select(ba => ba.AuthorId).ToHashSet();
        var targetIds = newAuthorIds.ToHashSet();

        // Премахваме връзките към автори, които вече ги няма в новия списък.
        foreach (var link in book.BookAuthors.Where(ba => !targetIds.Contains(ba.AuthorId)).ToList())
            book.BookAuthors.Remove(link);

        // Добавяме връзки към новите автори.
        foreach (var authorId in targetIds.Where(aid => !currentIds.Contains(aid)))
            book.BookAuthors.Add(new BookAuthor { BookId = id, AuthorId = authorId });

        await _db.SaveChangesAsync();

        return await GetByIdAsync(id);
    }

    public async Task DeleteAsync(int id)
    {
        var book = await _db.Books.FirstOrDefaultAsync(b => b.BookId == id)
            ?? throw NotFoundException.For("Книга", id);

        // Редовете в BookAuthor изчезват каскадно (DeleteBehavior.Cascade).
        _db.Books.Remove(book);
        await _db.SaveChangesAsync();
    }

    /// <summary>
    /// Изисквана заявка №1: всички книги от даден автор, с информация за издателя.
    /// </summary>
    public async Task<IReadOnlyList<BookReadDto>> GetBooksByAuthorAsync(int authorId)
    {
        var authorExists = await _db.Authors.AnyAsync(a => a.AuthorId == authorId);
        if (!authorExists)
            throw NotFoundException.For("Автор", authorId);

        var books = await ReadQuery()
            // Филтрираме книгите, в които участва този автор — през navigation property.
            .Where(b => b.BookAuthors.Any(ba => ba.AuthorId == authorId))
            .OrderBy(b => b.Title)
            .ToListAsync();

        return _mapper.Map<List<BookReadDto>>(books);
    }

    /// <summary>
    /// Изисквана заявка №3: всички книги на конкретен издател.
    /// </summary>
    public async Task<IReadOnlyList<BookReadDto>> GetBooksByPublisherAsync(int publisherId)
    {
        var publisherExists = await _db.Publishers.AnyAsync(p => p.PublisherId == publisherId);
        if (!publisherExists)
            throw NotFoundException.For("Издател", publisherId);

        var books = await ReadQuery()
            .Where(b => b.PublisherId == publisherId)
            .OrderBy(b => b.PublishDate)
            .ToListAsync();

        return _mapper.Map<List<BookReadDto>>(books);
    }

    // ---------- Помощни (private) методи ----------

    private async Task EnsurePublisherExistsAsync(int publisherId)
    {
        var exists = await _db.Publishers.AnyAsync(p => p.PublisherId == publisherId);
        if (!exists)
            throw NotFoundException.For("Издател", publisherId);
    }

    /// <summary>
    /// Премахва дубликати от подадените ID-та и проверява, че всички автори
    /// съществуват. Връща изчистения списък или хвърля грешка при липсващ автор.
    /// </summary>
    private async Task<List<int>> GetValidatedAuthorIdsAsync(IEnumerable<int> authorIds)
    {
        var distinctIds = authorIds.Distinct().ToList();

        var existingCount = await _db.Authors
            .CountAsync(a => distinctIds.Contains(a.AuthorId));

        if (existingCount != distinctIds.Count)
            throw new NotFoundException("Един или повече от посочените автори не съществуват.");

        return distinctIds;
    }
}
