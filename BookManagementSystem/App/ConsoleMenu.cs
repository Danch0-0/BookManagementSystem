using BookManagementSystem.DTOs.Authors;
using BookManagementSystem.DTOs.Books;
using BookManagementSystem.DTOs.Publishers;
using BookManagementSystem.Exceptions;
using BookManagementSystem.Interfaces;
using FluentValidation;

namespace BookManagementSystem.App;

/// <summary>
/// Интерактивното конзолно меню — това е „входът" на приложението за краен потребител.
///
/// Забележи: тук НЯМА бизнес логика и НЯМА достъп до база. Менюто само чете вход,
/// вика услугите (през техните интерфейси) и показва резултата. Точно затова, ако
/// утре сложиш Web API вместо конзола, услугите остават непокътнати — сменя се само
/// този тънък слой. Услугите идват през конструктора (Dependency Injection).
/// </summary>
public class ConsoleMenu
{
    private readonly IPublisherService _publishers;
    private readonly IAuthorService _authors;
    private readonly IBookService _books;

    public ConsoleMenu(
        IPublisherService publishers,
        IAuthorService authors,
        IBookService books)
    {
        _publishers = publishers;
        _authors = authors;
        _books = books;
    }

    public async Task RunAsync()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== Система за управление на книги ===");
            Console.WriteLine("1) Издатели");
            Console.WriteLine("2) Автори");
            Console.WriteLine("3) Книги");
            Console.WriteLine("4) Справки");
            Console.WriteLine("0) Изход");

            switch (InputReader.ReadRequired("Избор: "))
            {
                case "1": await PublishersMenuAsync(); break;
                case "2": await AuthorsMenuAsync(); break;
                case "3": await BooksMenuAsync(); break;
                case "4": await QueriesMenuAsync(); break;
                case "0": Console.WriteLine("Довиждане!"); return;
                default: Console.WriteLine("Невалиден избор."); break;
            }
        }
    }

    // ======================= ИЗДАТЕЛИ =======================

    private async Task PublishersMenuAsync()
    {
        while (true)
        {
            Console.WriteLine("\n-- Издатели --");
            Console.WriteLine("1) Списък  2) Добави  3) Редактирай  4) Изтрий  0) Назад");
            switch (InputReader.ReadRequired("Избор: "))
            {
                case "1":
                    await RunSafelyAsync(async () =>
                    {
                        var list = await _publishers.GetAllAsync();
                        if (list.Count == 0) Console.WriteLine("  (няма издатели)");
                        foreach (var p in list)
                            Console.WriteLine($"  #{p.PublisherId} {p.Name} | {p.Address}");
                    });
                    break;

                case "2":
                    await RunSafelyAsync(async () =>
                    {
                        var dto = new PublisherCreateDto
                        {
                            Name = InputReader.ReadRequired("Име: "),
                            Address = InputReader.ReadOptional("Адрес (по избор): ")
                        };
                        var created = await _publishers.CreateAsync(dto);
                        Console.WriteLine($"  Създаден издател #{created.PublisherId}.");
                    });
                    break;

                case "3":
                    await RunSafelyAsync(async () =>
                    {
                        var id = InputReader.ReadInt("ID на издател за редакция: ");
                        var dto = new PublisherUpdateDto
                        {
                            Name = InputReader.ReadRequired("Ново име: "),
                            Address = InputReader.ReadOptional("Нов адрес (по избор): ")
                        };
                        await _publishers.UpdateAsync(id, dto);
                        Console.WriteLine("  Издателят е обновен.");
                    });
                    break;

                case "4":
                    await RunSafelyAsync(async () =>
                    {
                        var id = InputReader.ReadInt("ID на издател за триене: ");
                        await _publishers.DeleteAsync(id);
                        Console.WriteLine("  Издателят е изтрит.");
                    });
                    break;

                case "0": return;
                default: Console.WriteLine("Невалиден избор."); break;
            }
        }
    }

    // ======================= АВТОРИ =======================

    private async Task AuthorsMenuAsync()
    {
        while (true)
        {
            Console.WriteLine("\n-- Автори --");
            Console.WriteLine("1) Списък  2) Добави  3) Редактирай  4) Изтрий  0) Назад");
            switch (InputReader.ReadRequired("Избор: "))
            {
                case "1":
                    await RunSafelyAsync(async () =>
                    {
                        var list = await _authors.GetAllAsync();
                        if (list.Count == 0) Console.WriteLine("  (няма автори)");
                        foreach (var a in list)
                            Console.WriteLine($"  #{a.AuthorId} {a.FirstName} {a.LastName}");
                    });
                    break;

                case "2":
                    await RunSafelyAsync(async () =>
                    {
                        var dto = new AuthorCreateDto
                        {
                            FirstName = InputReader.ReadRequired("Име: "),
                            LastName = InputReader.ReadRequired("Фамилия: "),
                            DateOfBirth = InputReader.ReadOptionalDate("Дата на раждане ГГГГ-ММ-ДД (по избор): "),
                            Biography = InputReader.ReadRequired("Биография: ")
                        };
                        var created = await _authors.CreateAsync(dto);
                        Console.WriteLine($"  Създаден автор #{created.AuthorId}.");
                    });
                    break;

                case "3":
                    await RunSafelyAsync(async () =>
                    {
                        var id = InputReader.ReadInt("ID на автор за редакция: ");
                        var dto = new AuthorUpdateDto
                        {
                            FirstName = InputReader.ReadRequired("Ново име: "),
                            LastName = InputReader.ReadRequired("Нова фамилия: "),
                            DateOfBirth = InputReader.ReadOptionalDate("Нова дата на раждане (по избор): "),
                            Biography = InputReader.ReadRequired("Нова биография: ")
                        };
                        await _authors.UpdateAsync(id, dto);
                        Console.WriteLine("  Авторът е обновен.");
                    });
                    break;

                case "4":
                    await RunSafelyAsync(async () =>
                    {
                        var id = InputReader.ReadInt("ID на автор за триене: ");
                        await _authors.DeleteAsync(id);
                        Console.WriteLine("  Авторът е изтрит.");
                    });
                    break;

                case "0": return;
                default: Console.WriteLine("Невалиден избор."); break;
            }
        }
    }

    // ======================= КНИГИ =======================

    private async Task BooksMenuAsync()
    {
        while (true)
        {
            Console.WriteLine("\n-- Книги --");
            Console.WriteLine("1) Списък  2) Добави  3) Редактирай  4) Изтрий  0) Назад");
            switch (InputReader.ReadRequired("Избор: "))
            {
                case "1":
                    await RunSafelyAsync(async () =>
                    {
                        var list = await _books.GetAllAsync();
                        if (list.Count == 0) Console.WriteLine("  (няма книги)");
                        foreach (var b in list)
                            PrintBook(b);
                    });
                    break;

                case "2":
                    await RunSafelyAsync(async () =>
                    {
                        Console.WriteLine("  (Съвет: първо добавете издател и автори, за да знаете техните ID-та.)");
                        var dto = new BookCreateDto
                        {
                            Title = InputReader.ReadRequired("Заглавие: "),
                            Genre = InputReader.ReadOptional("Жанр (по избор): "),
                            PublishDate = InputReader.ReadDate("Дата на публикуване ГГГГ-ММ-ДД: "),
                            PublisherId = InputReader.ReadInt("ID на издател: "),
                            AuthorIds = InputReader.ReadIntList("ID-та на автори (разделени със запетая): ")
                        };
                        var created = await _books.CreateAsync(dto);
                        Console.WriteLine($"  Създадена книга #{created.BookId}.");
                    });
                    break;

                case "3":
                    await RunSafelyAsync(async () =>
                    {
                        var id = InputReader.ReadInt("ID на книга за редакция: ");
                        var dto = new BookUpdateDto
                        {
                            Title = InputReader.ReadRequired("Ново заглавие: "),
                            Genre = InputReader.ReadOptional("Нов жанр (по избор): "),
                            PublishDate = InputReader.ReadDate("Нова дата на публикуване ГГГГ-ММ-ДД: "),
                            PublisherId = InputReader.ReadInt("ID на издател: "),
                            AuthorIds = InputReader.ReadIntList("ID-та на автори (разделени със запетая): ")
                        };
                        await _books.UpdateAsync(id, dto);
                        Console.WriteLine("  Книгата е обновена.");
                    });
                    break;

                case "4":
                    await RunSafelyAsync(async () =>
                    {
                        var id = InputReader.ReadInt("ID на книга за триене: ");
                        await _books.DeleteAsync(id);
                        Console.WriteLine("  Книгата е изтрита.");
                    });
                    break;

                case "0": return;
                default: Console.WriteLine("Невалиден избор."); break;
            }
        }
    }

    // ======================= СПРАВКИ (заявките) =======================

    private async Task QueriesMenuAsync()
    {
        while (true)
        {
            Console.WriteLine("\n-- Справки --");
            Console.WriteLine("1) Книги от автор");
            Console.WriteLine("2) Автори на книга");
            Console.WriteLine("3) Книги на издател");
            Console.WriteLine("0) Назад");
            switch (InputReader.ReadRequired("Избор: "))
            {
                case "1":
                    await RunSafelyAsync(async () =>
                    {
                        var authorId = InputReader.ReadInt("ID на автор: ");
                        var list = await _books.GetBooksByAuthorAsync(authorId);
                        if (list.Count == 0) Console.WriteLine("  (няма книги)");
                        foreach (var b in list) PrintBook(b);
                    });
                    break;

                case "2":
                    await RunSafelyAsync(async () =>
                    {
                        var bookId = InputReader.ReadInt("ID на книга: ");
                        var list = await _authors.GetAuthorsOfBookAsync(bookId);
                        if (list.Count == 0) Console.WriteLine("  (няма автори)");
                        foreach (var a in list)
                            Console.WriteLine($"  #{a.AuthorId} {a.FirstName} {a.LastName}");
                    });
                    break;

                case "3":
                    await RunSafelyAsync(async () =>
                    {
                        var publisherId = InputReader.ReadInt("ID на издател: ");
                        var list = await _books.GetBooksByPublisherAsync(publisherId);
                        if (list.Count == 0) Console.WriteLine("  (няма книги)");
                        foreach (var b in list) PrintBook(b);
                    });
                    break;

                case "0": return;
                default: Console.WriteLine("Невалиден избор."); break;
            }
        }
    }

    // ======================= Помощни =======================

    private static void PrintBook(BookReadDto b)
    {
        var authors = string.Join(", ", b.Authors.Select(a => $"{a.FirstName} {a.LastName}"));
        Console.WriteLine($"  #{b.BookId} {b.Title} ({b.PublishDate:yyyy-MM-dd}) " +
                          $"| издател: {b.PublisherName} | автори: {authors}");
    }

    /// <summary>
    /// Изпълнява действие и хваща на едно място всички очаквани грешки, за да покаже
    /// приятелско съобщение вместо да „забие" програмата. Това е централизираната
    /// обработка на грешки за конзолния слой.
    /// </summary>
    private static async Task RunSafelyAsync(Func<Task> action)
    {
        try
        {
            await action();
        }
        catch (ValidationException ex)
        {
            Console.WriteLine("  Данните са невалидни:");
            foreach (var error in ex.Errors)
                Console.WriteLine($"    - {error.ErrorMessage}");
        }
        catch (NotFoundException ex)
        {
            Console.WriteLine($"  Грешка: {ex.Message}");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"  Грешка: {ex.Message}");
        }
    }
}
