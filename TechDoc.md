# Technická dokumentace

## Spuštění aplikace

Nejprve je potřeba nastavit uživatelská tajemství pro webový projekt `ContractCRM`.

V adresáři projektu spusťte:

```bash
cd ContractCRM
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=...;Database=ContractCRM;Trusted_Connection=True;TrustServerCertificate=True"
dotnet user-secrets set "Seed:AdminUser:Email" "admin@contract.crm"
dotnet user-secrets set "Seed:AdminUser:Password" "Admin12345"
```

Hodnotu connection stringu upravte podle lokální SQL Server databáze.

Heslo administrátora musí splňovat pravidla Identity:

- minimálně 8 znaků
- alespoň jedno číslo
- alespoň jedno velké písmeno
- alespoň jedno malé písmeno

Databáze se migruje při startu aplikace automaticky.

Spuštění aplikace:

```bash
dotnet run --project ContractCRM
```

Po spuštění se automaticky založí základní instituce a administrátorský uživatel, pokud ještě neexistují.

## Architektura

Aplikace je rozdělena do tří hlavních projektů:

- `ContractCRM` - ASP.NET Core MVC webová aplikace
- `ContractCRM.Core` - doménové entity, DTO, rozhraní služeb a aplikační služby
- `ContractCRM.Infrastructure` - Entity Framework Core, konfigurace databáze, Identity a seed dat

Webová vrstva používá controllery, ViewModely a Razor views.

## Doménový model

Základní entity:

- `Contract` - smlouva
- `Client` - klient
- `Advisor` - poradce
- `Institution` - instituce
- `ContractAdvisor` - vazební entita mezi smlouvou a poradcem

Smlouva má jednoho klienta, jednu instituci a více poradců. Jeden poradce ve smlouvě může být označen jako správce smlouvy.

## Databáze a EF Core

Přístup k databázi je řešen pomocí Entity Framework Core.

`ApplicationDbContext` obsahuje DbSety pro hlavní entity a aplikuje konfigurace z projektu `Infrastructure`.

Konfigurace entit nastavují:

- primární klíče
- povinná pole
- délky textových polí
- indexy
- vztahy mezi entitami
- globální filtry pro soft delete

## Soft delete

Entity odvozené od `SoftDeletableEntity` nejsou fyzicky mazány.

Při volání `Remove` se v `ApplicationDbContext` nastaví:

- `IsDeleted = true`
- `DeletedAt`
- `UpdatedAt`

Běžné dotazy používají globální query filter a odstraněné záznamy nezobrazují.

Obnova záznamů používá `IgnoreQueryFilters()` a nastaví:

- `IsDeleted = false`
- `DeletedAt = null`

## Identity

Autentizace je řešena pomocí ASP.NET Core Identity.

Použitá entita uživatele:

- `ApplicationUser`

Login a logout jsou řešeny přes `LoginService` a `AccountController`.

## Aplikační služby

Hlavní aplikační služby:

- `ContractService`
- `ClientService`
- `AdvisorService`

Služby pracují přes `IApplicationDbContext`, vrací DTO objekty a provádějí základní operace:

- stránkované seznamy
- vyhledávání
- detail
- vytvoření
- úprava
- soft delete
- obnovení odstraněných záznamů

## MVC vrstva

Každá hlavní entita má vlastní controller a views:

- `ContractsController`
- `ClientsController`
- `AdvisorsController`

Používají se samostatné ViewModely pro:

- seznam
- řádek tabulky
- detail
- create/edit formulář

Create a Edit formuláře používají společný Upsert view.

## Vazba smlouvy a poradců

Vztah mezi smlouvou a poradci je uložen v tabulce `ContractAdvisors`.

Při ukládání smlouvy se kontroluje, aby správce smlouvy byl vždy zároveň účastníkem smlouvy.

Účastníky lze ve formuláři smlouvy přidávat a odebírat bez JavaScriptu pomocí běžných POST akcí controlleru.

## Seed dat

Při startu aplikace se spouští seed infrastruktury.

Seed vytváří:

- základní instituce
- administrátorského uživatele, pokud jsou hodnoty nastavené v konfiguraci
