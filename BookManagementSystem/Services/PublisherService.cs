using AutoMapper;
using BookManagementSystem.Data;
using BookManagementSystem.DTOs.Publishers;
using BookManagementSystem.Exceptions;
using BookManagementSystem.Interfaces;
using BookManagementSystem.Models;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace BookManagementSystem.Services;

/// <summary>
/// Бизнес логиката за издатели.
///
/// Всички зависимости (база, мапър, валидатор) идват през конструктора —
/// Dependency Inversion. Никъде не създаваме обекти с "new" (освен самите entity-та
/// при запис), а разчитаме DI контейнерът да ни ги подаде.
/// </summary>
public class PublisherService : IPublisherService
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;
    private readonly IValidator<IPublisherInput> _validator;

    public PublisherService(
        AppDbContext db,
        IMapper mapper,
        IValidator<IPublisherInput> validator)
    {
        _db = db;
        _mapper = mapper;
        _validator = validator;
    }

    public async Task<IReadOnlyList<PublisherReadDto>> GetAllAsync()
    {
        // AsNoTracking: това е само четене, не следим промени → по-бързо и по-леко.
        var publishers = await _db.Publishers
            .AsNoTracking()
            .OrderBy(p => p.Name)
            .ToListAsync();

        return _mapper.Map<List<PublisherReadDto>>(publishers);
    }

    public async Task<PublisherReadDto> GetByIdAsync(int id)
    {
        var publisher = await _db.Publishers
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.PublisherId == id)
            ?? throw NotFoundException.For("Издател", id);

        return _mapper.Map<PublisherReadDto>(publisher);
    }

    public async Task<PublisherReadDto> CreateAsync(PublisherCreateDto dto)
    {
        // Първо валидираме входа. ValidateAndThrowAsync хвърля ValidationException
        // със списък от грешки, ако нещо не е наред.
        await _validator.ValidateAndThrowAsync(dto);

        var entity = _mapper.Map<Publisher>(dto);

        _db.Publishers.Add(entity);
        await _db.SaveChangesAsync();

        return _mapper.Map<PublisherReadDto>(entity);
    }

    public async Task<PublisherReadDto> UpdateAsync(int id, PublisherUpdateDto dto)
    {
        await _validator.ValidateAndThrowAsync(dto);

        // Тук НЕ ползваме AsNoTracking — искаме EF да следи обекта, за да запише промените.
        var entity = await _db.Publishers.FirstOrDefaultAsync(p => p.PublisherId == id)
            ?? throw NotFoundException.For("Издател", id);

        // AutoMapper копира стойностите от DTO върху вече заредения entity.
        _mapper.Map(dto, entity);

        await _db.SaveChangesAsync();

        return _mapper.Map<PublisherReadDto>(entity);
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _db.Publishers.FirstOrDefaultAsync(p => p.PublisherId == id)
            ?? throw NotFoundException.For("Издател", id);

        // Заради DeleteBehavior.Restrict базата няма да позволи триене, ако издателят
        // има книги. Проверяваме предварително, за да върнем ясно съобщение вместо
        // сурова грешка от базата.
        var hasBooks = await _db.Books.AnyAsync(b => b.PublisherId == id);
        if (hasBooks)
            throw new InvalidOperationException(
                "Издателят не може да бъде изтрит, защото има свързани книги.");

        _db.Publishers.Remove(entity);
        await _db.SaveChangesAsync();
    }
}
