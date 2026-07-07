using BookManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookManagementSystem.Configurations;

/// <summary>
/// Конфигурация на join таблицата BookAuthor — сърцето на връзката Много-към-Много.
/// </summary>
public class BookAuthorConfiguration : IEntityTypeConfiguration<BookAuthor>
{
    public void Configure(EntityTypeBuilder<BookAuthor> builder)
    {
        // Композитен първичен ключ (BookId, AuthorId).
        // Гарантира уникалност на двойката книга/автор.
        builder.HasKey(ba => new { ba.BookId, ba.AuthorId });

        // Връзка към книгата.
        builder.HasOne(ba => ba.Book)
               .WithMany(b => b.BookAuthors)
               .HasForeignKey(ba => ba.BookId)
               // Cascade: изтрием ли книга, свързаните ѝ BookAuthor редове
               // изчезват автоматично (връзката няма смисъл без книгата).
               .OnDelete(DeleteBehavior.Cascade);

        // Връзка към автора.
        builder.HasOne(ba => ba.Author)
               .WithMany(a => a.BookAuthors)
               .HasForeignKey(ba => ba.AuthorId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
