using BookManagementSystem.DTOs.Authors;
using FluentValidation;

namespace BookManagementSystem.Validators;

/// <summary>
/// Валидатор за автор. Ключово изискване на заданието: Biography не може да е празна.
/// </summary>
public class AuthorValidator : AbstractValidator<IAuthorInput>
{
    public AuthorValidator()
    {
        RuleFor(a => a.FirstName)
            .NotEmpty().WithMessage("Собственото име е задължително.")
            .MaximumLength(100);

        RuleFor(a => a.LastName)
            .NotEmpty().WithMessage("Фамилията е задължителна.")
            .MaximumLength(100);

        // Изрично изискване от заданието.
        RuleFor(a => a.Biography)
            .NotEmpty().WithMessage("Биографията не може да бъде празна.")
            .MaximumLength(4000);

        // Ако е подадена дата на раждане, тя трябва да е в миналото.
        // "When" налага правилото само когато стойността я има (не е null).
        When(a => a.DateOfBirth.HasValue, () =>
        {
            RuleFor(a => a.DateOfBirth!.Value)
                .LessThan(DateTime.Today)
                .WithMessage("Датата на раждане трябва да е в миналото.");
        });
    }
}
