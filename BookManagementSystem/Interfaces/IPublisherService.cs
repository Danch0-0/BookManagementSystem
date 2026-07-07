using BookManagementSystem.DTOs.Publishers;

namespace BookManagementSystem.Interfaces;

/// <summary>
/// Договор за услугата за издатели.
///
/// Защо отделен, тесен интерфейс (Interface Segregation Principle): всеки тип
/// услуга има собствен интерфейс, вместо един голям "IService" за всичко. Освен
/// това кодът зависи от абстракцията (интерфейса), а не от конкретния клас
/// (Dependency Inversion) — което улеснява тестовете и замяната на реализацията.
/// Всички операции са асинхронни (Task), както изисква заданието.
/// </summary>
public interface IPublisherService
{
    Task<IReadOnlyList<PublisherReadDto>> GetAllAsync();
    Task<PublisherReadDto> GetByIdAsync(int id);
    Task<PublisherReadDto> CreateAsync(PublisherCreateDto dto);
    Task<PublisherReadDto> UpdateAsync(int id, PublisherUpdateDto dto);
    Task DeleteAsync(int id);
}
