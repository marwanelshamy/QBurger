# QBurger

Online ordering site for Q Burger — a burger restaurant with three branches in Cairo
(New Cairo, Heliopolis, El Shorouk). Customers browse the menu, build a cart, and place
delivery or pickup orders as a guest or a registered user. Staff manage the menu, offers,
promo codes, branches, reviews and orders from an admin panel.

Built with ASP.NET Core MVC (.NET 10), EF Core + SQL Server, and ASP.NET Core Identity.
Interface is Arabic (RTL).

## Requirements

- .NET 10 SDK
- SQL Server (LocalDB / Express is fine)

## Configuration

The connection string and admin seed are **deliberately not in `appsettings.json`**, so the
repository carries no infrastructure details or credentials. The app will refuse to start
without them.

### Local development — User Secrets

```bash
cd QBurger
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=(localdb)\\MSSQLLocalDB;Database=QBurger;Trusted_Connection=True;TrustServerCertificate=True"
dotnet user-secrets set "AdminSeed:Email" "you@example.com"
dotnet user-secrets set "AdminSeed:Password" "<a strong password, 10+ chars>"
```

### Production — environment variables

User Secrets are loaded **only in Development**. On a server you must supply these as
environment variables (note the `__` double-underscore separator):

```
ConnectionStrings__DefaultConnection=...
AdminSeed__Email=...
AdminSeed__Password=...
AllowedHosts=qburger.com;www.qburger.com
```

`AdminSeed` is required on first production boot. If it is missing, the app disables the
legacy admin account and you are left with no way in.

## Running

```bash
dotnet restore
dotnet ef database update --project QBurger
dotnet run --project QBurger --launch-profile https
```

The database is seeded with the real menu, branches and extras on first run.

## Security notes

- Passwords: minimum 10 characters, lockout after 5 failed attempts for 15 minutes.
- Per-IP rate limiting on auth (20 / 5 min) and checkout and reviews (15 / 5 min).
- Nonce-based Content-Security-Policy; all CDN assets are version-pinned with SRI hashes.
- Card data is never entered or stored in this application — online payment hands off to
  the provider's hosted page.
- `dotnet list package --vulnerable` must stay clean; `NU1903`/`NU1904` are build errors.

## Project layout

```
QBurger/
  Controllers/         MVC controllers (public + Admin/)
  Views/               Razor views
  ViewModels/          Per-screen view models
  Middleware/          Security headers / CSP nonce
  Migrations/          EF Core migrations
  QBurger.Core/        Entities, enums, DTOs, service interfaces
  QBurger.Infrastructure/  EF context, repositories, services, seeding
  QBurger.Shared/      Shared constants
```
