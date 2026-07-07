using BookManagementSystem.App;
using BookManagementSystem.Data;
using BookManagementSystem.Interfaces;
using BookManagementSystem.Mapping;
using BookManagementSystem.Services;
using BookManagementSystem.Validators;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

// Използваме generic host builder — оттук идва "builder.Services", както в заданието.
// HostApplicationBuilder автоматично зарежда appsettings.json.
var builder = Host.CreateApplicationBuilder(args);

// --- Избор на база данни (лесно превключваем през appsettings.json) ---
var provider = builder.Configuration.GetValue<string>("DatabaseProvider") ?? "SqlServer";
var connectionString = builder.Configuration.GetConnectionString(provider)
    ?? throw new InvalidOperationException(
        $"Липсва connection string за провайдър '{provider}'.");

// Регистрираме DbContext. Изборът на провайдър е тук, а не в самия контекст —
// така контекстът е независим от базата (Dependency Inversion). За да минеш на
// SQLite, просто смени "DatabaseProvider" на "Sqlite" в appsettings.json.
builder.Services.AddDbContext<AppDbContext>(options =>
{
    if (provider.Equals("Sqlite", StringComparison.OrdinalIgnoreCase))
        options.UseSqlite(connectionString);
    else
        options.UseSqlServer(connectionString);
});

// AutoMapper: посочваме типа на профила; той сканира този assembly за всички профили.
builder.Services.AddAutoMapper(typeof(AutoMapperProfile));

// FluentValidation: регистрира всички валидатори от assembly-то на BookValidator
// (Publisher/Book/Author). Регистрират се като IValidator<T>.
builder.Services.AddValidatorsFromAssemblyContaining<BookValidator>();

// Регистрация на услугите като Scoped — точно както изисква заданието.
// Зависим от интерфейсите (абстракции), не от конкретните класове.
builder.Services.AddScoped<IPublisherService, PublisherService>();
builder.Services.AddScoped<IAuthorService, AuthorService>();
builder.Services.AddScoped<IBookService, BookService>();

// Регистрираме и самото меню — то получава трите услуги през конструктора.
builder.Services.AddScoped<ConsoleMenu>();

using var host = builder.Build();

// Създаваме scope, защото DbContext и услугите са Scoped, а конзолното приложение
// няма автоматичен "request scope" както уеб приложение.
using (var scope = host.Services.CreateScope())
{
    var sp = scope.ServiceProvider;
    var db = sp.GetRequiredService<AppDbContext>();

    // Прилага всички чакащи миграции (създава базата, ако я няма).
    // ВАЖНО: първо трябва да има поне една миграция — виж README (Add-Migration).
    await db.Database.MigrateAsync();

    // Стартираме интерактивното меню. То се върти, докато потребителят избере „Изход".
    var menu = sp.GetRequiredService<ConsoleMenu>();
    await menu.RunAsync();
}
