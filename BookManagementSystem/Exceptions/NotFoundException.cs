namespace BookManagementSystem.Exceptions;

/// <summary>
/// Собствено изключение за случая "търсеният запис не съществува".
///
/// Защо собствен тип, а не обикновен Exception: така на едно централно място
/// (напр. в Program.cs или бъдещ middleware) можем да хванем точно този тип и да
/// върнем смислено съобщение, вместо да гадаем по текста. Услугите хвърлят него,
/// когато книга/автор/издател не бъде намерен.
/// </summary>
public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message)
    {
    }

    // Удобен помощен конструктор: NotFoundException.For("Книга", 5)
    public static NotFoundException For(string entityName, object id)
        => new($"{entityName} с идентификатор {id} не е намерен(а).");
}
