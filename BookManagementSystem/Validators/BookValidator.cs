using BookManagementSystem.DTOs.Books;
using FluentValidation;

namespace BookManagementSystem.Validators;

/// <summary>
/// Валидатор за книга. Ключово изискване на заданието: PublishDate не може да е в бъдещето.
/// </summary>
public class BookValidator : AbstractValidator<IBookInput>
{
    public BookValidator()
    {
        RuleFor(b => b.Title)
            .NotEmpty().WithMessage("Заглавието е задължително.")
            .MaximumLength(300);

        RuleFor(b => b.Genre)
            .MaximumLength(100);

        // Изрично изискване от заданието.
        RuleFor(b => b.PublishDate)
            .LessThanOrEqualTo(DateTime.Today)
            .WithMessage("Датата на публикуване не може да бъде в бъдещето.");

        RuleFor(b => b.PublisherId)
            .GreaterThan(0).WithMessage("Трябва да е избран валиден издател.");

        // Книгата трябва да има поне един автор.
        RuleFor(b => b.AuthorIds)
            .NotEmpty().WithMessage("Книгата трябва да има поне един автор.");

        // Всеки ID на автор трябва да е положително число.
        RuleForEach(b => b.AuthorIds)
            .GreaterThan(0).WithMessage("Идентификаторът на автор трябва да е валиден.");
    }
}
