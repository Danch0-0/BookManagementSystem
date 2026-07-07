using BookManagementSystem.DTOs.Publishers;
using FluentValidation;

namespace BookManagementSystem.Validators;

/// <summary>
/// Валидатор за издател. Работи върху IPublisherInput, затова покрива и Create,
/// и Update DTO-тата наведнъж.
///
/// Защо отделен клас (а не Data Annotations): валидацията е самостоятелна
/// отговорност (Single Responsibility) и е лесна за тестване изолирано.
/// </summary>
public class PublisherValidator : AbstractValidator<IPublisherInput>
{
    public PublisherValidator()
    {
        RuleFor(p => p.Name)
            .NotEmpty().WithMessage("Името на издателя е задължително.")
            .MaximumLength(200).WithMessage("Името може да е най-много 200 символа.");

        RuleFor(p => p.Address)
            .MaximumLength(400).WithMessage("Адресът може да е най-много 400 символа.");
    }
}
