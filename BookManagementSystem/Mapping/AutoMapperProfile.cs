using AutoMapper;
using BookManagementSystem.DTOs.Authors;
using BookManagementSystem.DTOs.Books;
using BookManagementSystem.DTOs.Publishers;
using BookManagementSystem.Models;

namespace BookManagementSystem.Mapping;

/// <summary>
/// Единственият AutoMapper профил в проекта.
///
/// Защо AutoMapper: за да НЕ пишем ръчно "dto.Name = entity.Name; ..." навсякъде.
/// Ръчното мапване е досадно, дублирано и лесно се къса при промяна. Профилът
/// централизира всички правила за преобразуване на едно място (Single Responsibility).
/// </summary>
public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        // ---------- Publisher ----------
        CreateMap<PublisherCreateDto, Publisher>();
        CreateMap<PublisherUpdateDto, Publisher>();
        CreateMap<Publisher, PublisherReadDto>();

        // ---------- Author ----------
        CreateMap<AuthorCreateDto, Author>();
        CreateMap<AuthorUpdateDto, Author>();
        CreateMap<Author, AuthorReadDto>();

        // ---------- Book ----------
        // Вход → entity: игнорираме BookAuthors, защото връзките с авторите ги
        // изграждаме ръчно в услугата (от списъка AuthorIds). AutoMapper не бива
        // да ги пипа.
        CreateMap<BookCreateDto, Book>()
            .ForMember(dest => dest.BookAuthors, opt => opt.Ignore());

        CreateMap<BookUpdateDto, Book>()
            .ForMember(dest => dest.BookAuthors, opt => opt.Ignore());

        // Entity → изход: разгъваме издателя и авторите в удобни полета.
        CreateMap<Book, BookReadDto>()
            .ForMember(dest => dest.PublisherName,
                       opt => opt.MapFrom(src => src.Publisher != null ? src.Publisher.Name : null))
            // От BookAuthors вадим самите Author обекти; те се мапват към
            // AuthorReadDto чрез вече дефинирания по-горе Author → AuthorReadDto map.
            .ForMember(dest => dest.Authors,
                       opt => opt.MapFrom(src => src.BookAuthors.Select(ba => ba.Author)));
    }
}
