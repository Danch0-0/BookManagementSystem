# Book Management System (.NET 8, EF Core Code First)

Конзолно приложение, което демонстрира CRUD за издатели, книги и автори, връзки
1→Много и Много↔Много, валидация с FluentValidation, мапинг с AutoMapper и
трите изисквани заявки — построено по чиста слоеста архитектура и SOLID.

## Изисквания

- **.NET 8 SDK**
- **Visual Studio 2022** (17.8+) или VS Code / `dotnet` CLI
- **SQL Server LocalDB** (идва с Visual Studio; в Installer е под
  "Data storage and processing"). Ако нямаш LocalDB — виж секцията "Преминаване към SQLite".

## Стъпки за стартиране

1. Разархивирай и отвори `BookManagementSystem.sln` във Visual Studio 2022.
2. Възстанови NuGet пакетите (VS го прави автоматично; ръчно: `dotnet restore`).
3. Създай първата миграция (виж по-долу).
4. Приложи миграцията към базата.
5. Стартирай (за предпочитане **Ctrl+F5**, за да остане прозорецът отворен). Ще се
   появи интерактивно меню за въвеждане, редакция, триене и справки.

При първо стартиране базата е празна — добави първо издател и автори (за да имат ID),
после книга, която ги свързва.

## NuGet пакети (вече описани в .csproj)

При `restore` се теглят автоматично. За справка:

| Пакет | Версия | За какво |
|-------|--------|----------|
| Microsoft.EntityFrameworkCore.SqlServer | 8.0.10 | Провайдър за SQL Server |
| Microsoft.EntityFrameworkCore.Sqlite | 8.0.10 | Провайдър за SQLite (за превключване) |
| Microsoft.EntityFrameworkCore.Design | 8.0.10 | Инструменти за миграции (за `dotnet ef`) |
| Microsoft.EntityFrameworkCore.Tools | 8.0.10 | Cmdlet-ите в Package Manager Console (Add-Migration, Update-Database) |
| Microsoft.Extensions.Hosting | 8.0.1 | Generic Host: DI + четене на appsettings.json |
| AutoMapper | 12.0.1 | Мапинг Entity ↔ DTO |
| AutoMapper.Extensions.Microsoft.DependencyInjection | 12.0.1 | Регистрация на AutoMapper в DI |
| FluentValidation | 11.9.2 | Валидация |
| FluentValidation.DependencyInjectionExtensions | 11.9.2 | Регистрация на валидаторите в DI |

> Версиите са фиксирани за предвидим `restore`. Може да ги вдигнеш до по-нова
> версия в рамките на същия голям номер (напр. 8.0.x за EF Core).

Освен инструмента `Microsoft.EntityFrameworkCore.Design` (в проекта), трябва и
глобален инструмент за CLI миграции — **само ако** ползваш `dotnet ef` вместо
Package Manager Console:

```bash
dotnet tool install --global dotnet-ef
```

## Миграции

Кодът е Code First — таблиците се генерират от моделите чрез миграции.

### Вариант А: Package Manager Console (във Visual Studio)

`Tools → NuGet Package Manager → Package Manager Console`, после:

```powershell
Add-Migration InitialCreate
Update-Database
```

### Вариант Б: .NET CLI (терминал в папката на проекта)

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

- `Add-Migration InitialCreate` създава папка `Migrations/` с описание на схемата.
- `Update-Database` прилага миграцията и създава базата.
- Приложението също вика `db.Database.MigrateAsync()` при старт, така че след като
  веднъж има миграция, всяко следващо стартиране прилага чакащите промени само.

При промяна на модел: добави нова миграция (`Add-Migration <Име>`), после `Update-Database`.

## Преминаване към SQLite (без SQL Server)

1. В `appsettings.json` смени `"DatabaseProvider": "SqlServer"` на `"Sqlite"`.
2. Изтрий папката `Migrations/` (миграциите са специфични за провайдъра).
3. Създай наново миграцията и приложи я (командите по-горе).

Ще се появи файл `BookManagement.db` в изходната папка.

## Структура на проекта

```
Data/            AppDbContext + design-time фабрика за миграции
Models/          Publisher, Book, Author, BookAuthor
Configurations/  Fluent API конфигурации (по една на entity)
DTOs/            Create / Update / Read DTO-та (+ входни интерфейси)
Mapping/         AutoMapperProfile
Validators/      FluentValidation правила
Interfaces/      Договорите на услугите
Services/        Бизнес логиката + CRUD + заявките
Exceptions/      NotFoundException
App/             Интерактивно конзолно меню (ConsoleMenu + InputReader)
Program.cs       Конфигурация, DI, миграция, стартиране на менюто
```

## За хора, които клонират проекта от GitHub

Ако получаваш този проект през `git clone` (вместо архив), направи следното:

1. `git clone <адрес-на-репото>`
2. Отвори `BookManagementSystem.sln` във Visual Studio 2022 — пакетите (NuGet) се
   възстановяват автоматично при отваряне. От терминал: `dotnet restore`.
3. Увери се, че имаш **SQL Server LocalDB** (идва с Visual Studio) или превключи
   към SQLite (виж секцията по-горе).
4. Стартирай с **Ctrl+F5**.

Ако папка `Migrations/` **е включена** в репото (виж следващата секция за
инструкции към автора), не е нужно нищо повече — приложението само прилага
миграцията при старт (`MigrateAsync()` в `Program.cs`) и създава празна база
локално за теб. Ако папката **липсва**, пусни еднократно:

```
Add-Migration InitialCreate
Update-Database
```

(или `dotnet ef migrations add InitialCreate` / `dotnet ef database update`).

Всеки клонинг получава **своя собствена, празна** база данни — никой не наследява
чужди тестови данни, защото самата база (`.mdf`/`.ldf` файлове) никога не се качва
в Git, само описанието на схемата (миграцията).

## Трите изисквани заявки

- **Книги от даден автор (с издател):** `IBookService.GetBooksByAuthorAsync`
- **Автори на избрана книга:** `IAuthorService.GetAuthorsOfBookAsync`
- **Книги на конкретен издател:** `IBookService.GetBooksByPublisherAsync`
