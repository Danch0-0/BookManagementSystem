using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace BookManagementSystem.Data;

/// <summary>
/// Фабрика, която EF Core инструментите (Add-Migration / Update-Database) използват
/// по време на дизайн (design-time), за да създадат AppDbContext БЕЗ да стартират
/// цялото приложение.
///
/// Защо ни трябва: командите за миграции трябва да знаят кой провайдър и кой
/// connection string да ползват. Тук ги четем от appsettings.json, точно както
/// прави и Program.cs — така двете места са консистентни.
/// </summary>
public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        // Четем конфигурацията от текущата папка (папката на проекта при миграции).
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        var provider = configuration.GetValue<string>("DatabaseProvider") ?? "SqlServer";
        var connectionString = configuration.GetConnectionString(provider)
            ?? throw new InvalidOperationException(
                $"Липсва connection string за провайдър '{provider}' в appsettings.json.");

        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();

        // Един и същ избор на провайдър като в Program.cs.
        if (provider.Equals("Sqlite", StringComparison.OrdinalIgnoreCase))
            optionsBuilder.UseSqlite(connectionString);
        else
            optionsBuilder.UseSqlServer(connectionString);

        return new AppDbContext(optionsBuilder.Options);
    }
}
