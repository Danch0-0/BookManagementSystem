using AutoMapper;
using BookManagementSystem.Data;
using BookManagementSystem.DTOs.Authors;
using BookManagementSystem.Exceptions;
using BookManagementSystem.Interfaces;
using BookManagementSystem.Models;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace BookManagementSystem.Services;

/// <summary>
/// Бизнес логиката за автори.
/// </summary>
public class AuthorService : IAuthorService
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;
    private readonly IValidator<IAuthorInput> _validator;

    public AuthorService(
        AppDbContext db,
        IMapper mapper,
        IValidator<IAuthorInput> validator)
    {
        _db = db;
        _mapper = mapper;
        _validator = validator;
    }

    public async Task<IReadOnlyList<AuthorReadDto>> GetAllAsync()
    {
        var authors = await _db.Authors
            .AsNoTracking()
            .OrderBy(a => a.LastName)
            .ThenBy(a => a.FirstName)
            .ToListAsync();

        return _mapper.Map<List<AuthorReadDto>>(authors);
    }

    public async Task<AuthorReadDto> GetByIdAsync(int id)
    {
        var author = await _db.Authors
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.AuthorId == id)
            ?? throw NotFoundException.For("Автор", id);

        return _mapper.Map<AuthorReadDto>(author);
    }

    public async Task<AuthorReadDto> CreateAsync(AuthorCreateDto dto)
    {
        await _validator.ValidateAndThrowAsync(dto);

        var entity = _mapper.Map<Author>(dto);

        _db.Authors.Add(entity);
        await _db.SaveChangesAsync();

        return _mapper.Map<AuthorReadDto>(entity);
    }

    public async Task<AuthorReadDto> UpdateAsync(int id, AuthorUpdateDto dto)
    {
        await _validator.ValidateAndThrowAsync(dto);

        var entity = await _db.Authors.FirstOrDefaultAsync(a => a.AuthorId == id)
            ?? throw NotFoundException.For("Автор", id);

        _mapper.Map(dto, entity);

        await _db.SaveChangesAsync();

        return _mapper.Map<AuthorReadDto>(entity);
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _db.Authors.FirstOrDefaultAsync(a => a.AuthorId == id)
            ?? throw NotFoundException.For("Автор", id);

        // Връзките в BookAuthor ще се изтрият автоматично (DeleteBehavior.Cascade),
        // но самите книги остават — трием само автора и участията му.
        _db.Authors.Remove(entity);
        await _db.SaveChangesAsync();
    }

    /// <summary>
    /// Изисквана заявка №2: всички автори на избрана книга.
    /// </summary>
    public async Task<IReadOnlyList<AuthorReadDto>> GetAuthorsOfBookAsync(int bookId)
    {
        // Ако книгата не съществува → смислена грешка (изискване за error handling).
        var bookExists = await _db.Books.AnyAsync(b => b.BookId == bookId);
        if (!bookExists)
            throw NotFoundException.For("Книга", bookId);

        // Тръгваме от Authors и филтрираме тези, които имат участие в дадената книга.
        // Използваме navigation property (BookAuthors) вместо ръчен Join.
        var authors = await _db.Authors
            .AsNoTracking()
            .Where(a => a.BookAuthors.Any(ba => ba.BookId == bookId))
            .OrderBy(a => a.LastName)
            .ToListAsync();

        return _mapper.Map<List<AuthorReadDto>>(authors);
    }
}
