using BookManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookManagementSystem.Configurations;

/// <summary>
/// Конфигурация на таблицата Publishers чрез Fluent API.
///
/// Защо отделен клас: реализираме IEntityTypeConfiguration&lt;Publisher&gt;, за да
/// държим цялата конфигурация за издателя на едно място, вместо да претрупваме
/// метода OnModelCreating в DbContext. Това е Single Responsibility Principle на
/// практика — един клас = една отговорност (конфигурация само на Publisher).
/// </summary>
public class PublisherConfiguration : IEntityTypeConfiguration<Publisher>
{
    public void Configure(EntityTypeBuilder<Publisher> builder)
    {
        // Първичен ключ (Fluent API, не Data Annotations).
        builder.HasKey(p => p.PublisherId);

        // Задължително поле с максимална дължина — важно за схемата на базата
        // (nvarchar(200) вместо nvarchar(max)).
        builder.Property(p => p.Name)
               .IsRequired()
               .HasMaxLength(200);

        builder.Property(p => p.Address)
               .HasMaxLength(400);

        // Уникален индекс върху името (по избор според заданието).
        // Гарантира, че няма двама издатели с еднакво име.
        builder.HasIndex(p => p.Name).IsUnique();

        // Връзката Publisher (1) → Books (много) я конфигурираме в
        // BookConfiguration, за да не я дублираме на две места.
    }
}
