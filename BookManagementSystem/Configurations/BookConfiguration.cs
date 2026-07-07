using BookManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookManagementSystem.Configurations;

/// <summary>
/// Конфигурация на таблицата Books чрез Fluent API, включително връзката към издателя.
/// </summary>
public class BookConfiguration : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        builder.HasKey(b => b.BookId);

        builder.Property(b => b.Title)
               .IsRequired()
               .HasMaxLength(300);

        builder.Property(b => b.Genre)
               .HasMaxLength(100);

        builder.Property(b => b.PublishDate)
               .IsRequired();

        // --- Връзка 1 → Много: Publisher → Books ---
        // Конфигурираме я тук (на "много" страната) и не я повтаряме в
        // PublisherConfiguration.
        builder.HasOne(b => b.Publisher)          // всяка книга има един издател
               .WithMany(p => p.Books)            // издателят има много книги
               .HasForeignKey(b => b.PublisherId) // външният ключ
               // Restrict: не позволяваме триене на издател, ако има негови книги.
               // Така пазим данните от случайно каскадно изтриване на книги.
               .OnDelete(DeleteBehavior.Restrict);

        // Индекс по външния ключ — ускорява заявки "книги на даден издател".
        builder.HasIndex(b => b.PublisherId);
    }
}
