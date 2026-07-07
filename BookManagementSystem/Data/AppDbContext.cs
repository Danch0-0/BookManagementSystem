using BookManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace BookManagementSystem.Data;

/// <summary>
/// EF Core DbContext — единствената точка за връзка с базата.
///
/// Роля според Single Responsibility Principle: DbContext само управлява достъпа
/// до базата (сесия, промени, заявки). НЕ съдържа бизнес логика — тя е в услугите.
///
/// DbContext сам по себе си вече е реализация на шаблоните Unit of Work и
/// Repository, затова НЕ добавяме собствени репозитории отгоре (би било излишна
/// абстракция за проект от този мащаб).
/// </summary>
public class AppDbContext : DbContext
{
    // Опциите (провайдър, connection string) идват "отвън" през конструктора.
    // Това е Dependency Inversion: контекстът не знае и не решава коя е базата —
    // това се задава при регистрацията в Program.cs.
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    // Всеки DbSet е "таблица" от гледна точка на LINQ заявките.
    public DbSet<Publisher> Publishers => Set<Publisher>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Author> Authors => Set<Author>();
    public DbSet<BookAuthor> BookAuthors => Set<BookAuthor>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Автоматично прилага ВСИЧКИ класове, които реализират
        // IEntityTypeConfiguration<T> от този assembly. Така не изброяваме
        // конфигурациите една по една и добавянето на нова е "plug and play"
        // (Open/Closed Principle — разширяваме без да пипаме този метод).
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
