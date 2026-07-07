namespace BookManagementSystem.DTOs.Publishers;

/// <summary>
/// Общ "договор" (contract) за входните данни на издател.
///
/// Защо интерфейс: полетата за създаване и за редакция съвпадат. Като ги опишем
/// веднъж в интерфейс, можем да напишем ЕДИН валидатор
/// (AbstractValidator&lt;IPublisherInput&gt;), който работи и за Create, и за Update.
/// Това избягва дублиране (DRY) и държи броя валидатори минимален.
/// Използваме интерфейс (договор), а не наследяване на класове — така не въвеждаме
/// излишна класова йерархия (спазваме духа на Liskov/ISP).
/// </summary>
public interface IPublisherInput
{
    string Name { get; }
    string? Address { get; }
}

/// <summary>DTO за създаване на издател (входни данни от потребителя).</summary>
public class PublisherCreateDto : IPublisherInput
{
    public string Name { get; set; } = null!;
    public string? Address { get; set; }
}

/// <summary>DTO за редакция на издател.</summary>
public class PublisherUpdateDto : IPublisherInput
{
    public string Name { get; set; } = null!;
    public string? Address { get; set; }
}

/// <summary>
/// DTO за четене (изходни данни към потребителя).
/// Никога не връщаме самите entity класове навън — DTO-то ни дава контрол какво
/// точно излиза и предпазва от случайно "разкриване" на цялата обектна графа.
/// </summary>
public class PublisherReadDto
{
    public int PublisherId { get; set; }
    public string Name { get; set; } = null!;
    public string? Address { get; set; }
}
