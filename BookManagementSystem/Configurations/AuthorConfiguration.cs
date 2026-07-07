using BookManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookManagementSystem.Configurations;

/// <summary>
/// Конфигурация на таблицата Authors чрез Fluent API.
/// </summary>
public class AuthorConfiguration : IEntityTypeConfiguration<Author>
{
    public void Configure(EntityTypeBuilder<Author> builder)
    {
        builder.HasKey(a => a.AuthorId);

        builder.Property(a => a.FirstName)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(a => a.LastName)
               .IsRequired()
               .HasMaxLength(100);

        // Биографията е задължителна на ниво база (NOT NULL).
        // Правилото "да не е празен текст" се проверява допълнително от
        // FluentValidation преди запис.
        builder.Property(a => a.Biography)
               .IsRequired()
               .HasMaxLength(4000);

        // DateOfBirth е nullable в модела → колоната ще е NULL-able автоматично.
    }
}
