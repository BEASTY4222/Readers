# 📚 Readers

<div align="center">

### Find your next read. Meet the authors. Share the conversation.

[![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-Web-512BD4)](https://learn.microsoft.com/aspnet/core)
[![SQL Server](https://img.shields.io/badge/Database-SQL%20Server-CC2927?logo=microsoftsqlserver&logoColor=white)](https://www.microsoft.com/sql-server)
[![License](https://img.shields.io/badge/Project-Educational-7C3AED)](#current-scope)

</div>

Readers is a book discovery and community app. Explore a paginated catalog, browse author profiles, keep track of what you want to read, and join the conversation with likes and comments.

> [!IMPORTANT]
> This is an educational project, not a production-ready service. Review the security and deployment notes below before exposing an instance publicly.

## ✨ What you can do

### Discover books and authors

- Browse book covers and details, including genre, author, publisher, publication year, and page count.
- Search by title or author and filter by genre. Results are paginated, with **16 books per page**.
- Explore the author directory, featured authors, author profiles, and each author's books.
- Open book detail pages with reader activity and book metadata for search and social sharing.

### Make it your reading space

- Create an account and sign in to like books and add comments.
- Edit or delete your own comments; comment text is validated before saving.
- Set a reading status on a book: **Want to Read**, **Currently Reading**, or **Read**.
- Manage account details and password, enable authenticator-app two-factor authentication, and use recovery codes.
- Access Identity account tools for password reset and personal-data download or deletion.

### Built-in administration

- Admins can review comments and remove them from the moderation page.
- Optional maintenance mode can direct non-admin visitors to a maintenance page.
- The interface supports **English (United States)** and **Bulgarian (Bulgaria)**. Select Bulgarian with `?culture=bg-BG`.

## 🧰 Built with

| Area | Technology |
| --- | --- |
| Runtime | .NET 10 / ASP.NET Core |
| Web UI | ASP.NET Core MVC, Razor Views, and Identity Razor Pages |
| Data access | Entity Framework Core 10 |
| Database | Microsoft SQL Server |
| Accounts | ASP.NET Core Identity |
| Front end | HTML, CSS, JavaScript, Bootstrap, and jQuery |
| Tests | NUnit test project |

## 🗺️ Solution map

```text
Readers.slnx
├── Readers/                 Web app, MVC controllers/views, Identity pages, middleware, and assets
├── Readers.Core/            Service contracts and application services
├── Readers.Data/            EF Core context, entities, migrations, and database seeder
├── Readers.Common/          Shared limits and application constants
└── Readers.Tests/           Automated tests
```

## 🏗️ Architecture

Readers is organized into a web host, application services, and persistence projects. The web project uses **ASP.NET Core MVC controllers and Razor Views** for book and author pages, while account flows are handled by **ASP.NET Core Identity Razor Pages**. Controllers use injected services and create view models for the views. The services query or update the database through Entity Framework Core.

The solution is layered, but it is **not strict Clean Architecture**: `Readers.Core` directly references `Readers.Data` and its `ApplicationDbContext`.

| Project | Responsibility |
| --- | --- |
| `Readers` | ASP.NET Core host, dependency injection, middleware, MVC controllers/views, Identity pages, and routing. |
| `Readers.Core` | Service contracts, DTOs, and book, author, comment, and reading-shelf services. |
| `Readers.Data` | `ApplicationDbContext`, Identity persistence, entities, EF Core migrations, and startup data seeding. |
| `Readers.Common` | Shared types and constants, including reading statuses and application limits. |
| `Readers.Tests` | NUnit tests; uses EF Core InMemory and references Core/Data. It is not a runtime dependency of the web app. |

Run the test suite from the repository root with `dotnet test Readers.slnx`.

### Project dependencies

```mermaid
flowchart LR
	Web["Readers<br/>ASP.NET Core host"] --> Core["Readers.Core<br/>contracts and services"]
	Web --> Data["Readers.Data<br/>EF Core and Identity data"]
	Web --> Common["Readers.Common<br/>shared types and limits"]
	Core --> Data
	Data --> Common
	Tests["Readers.Tests<br/>NUnit tests"] --> Core
	Tests --> Data
```

### Request and startup flow

`Program.cs` configures the SQL Server `ApplicationDbContext`, Identity, scoped application services, localization, middleware, and routes. Before serving requests, it runs the database seeder. For a catalog request, a controller calls the relevant service; the service uses EF Core to retrieve or update data, and the controller renders the result through a Razor View. Identity requests are routed to Identity Razor Pages and use the same Identity-backed database.

```mermaid
flowchart TD
	Program["Program.cs<br/>register services, SQL Server, and Identity"] --> Seed["Startup seeding<br/>Admin role/account and sample catalog"]
	Seed --> Ready["Application ready"]
	Ready --> Listener["ASP.NET Core HTTP listener"]
	Browser["Browser"] --> Listener
	Listener --> Middleware["Middleware<br/>localization, HTTPS, authentication,<br/>authorization, activity, maintenance"]
	Middleware --> Endpoint{"Endpoint route"}

	Endpoint -->|Catalog| Controller["BooksController"]
	Controller --> Contract["IBookService"]
	Contract --> Service["BookService"]
	Service --> Context["ApplicationDbContext<br/>EF Core"]
	Context --> Database[("SQL Server")]
	Database --> Context
	Context --> Service
	Service --> Controller
	Controller --> ViewModel["BookIndexViewModel"]
	ViewModel --> View["Views/Books/Index.cshtml"]
	View --> Browser

	Endpoint -->|Account| IdentityPage["Identity Razor Page"]
	IdentityPage --> Identity["ASP.NET Core Identity"]
	Identity --> Context
	Context --> Identity
	Identity --> IdentityPage
	IdentityPage --> Browser
```

## 🚀 Get started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server or SQL Server LocalDB
- Entity Framework Core CLI (`dotnet ef`) to apply migrations

### 1. Restore packages

Run from the repository root:

```sh
dotnet restore Readers.slnx
```

### 2. Configure the database

The Development configuration uses **SQL Server LocalDB** through `ConnectionStrings:DevString` in `Readers/appsettings.Development.json`. The fallback `ConnectionStrings:DefaultConnection` in `Readers/appsettings.json` targets a local SQL Server instance (`Server=.`) and uses Windows integrated authentication.

To use another server in Development, override `ConnectionStrings__DevString`; in other environments, override `ConnectionStrings__DefaultConnection`. For example, in PowerShell:

```powershell
$env:ConnectionStrings__DevString = "Server=YOUR_SERVER;Database=ReadersDb;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True;"
```

Keep credentials out of source control. For local secrets, use .NET user secrets or environment variables rather than committing passwords to configuration files.

If the EF CLI is not installed, install the version matching the EF Core packages:

```sh
dotnet tool install --global dotnet-ef --version 10.0.12
```

### 3. Apply migrations

```sh
dotnet ef database update --project Readers.Data --startup-project Readers --context ApplicationDbContext
```

### 4. Run Readers

```sh
dotnet run --project Readers
```

Open the HTTPS URL printed in the terminal. To build the full solution:

```sh
dotnet build Readers.slnx
```

## 🗃️ Database and seed data

Entity Framework Core manages the SQL Server schema. The database includes books, authors, publishers, comments, likes, per-user reading statuses, and ASP.NET Core Identity data. Unique indexes prevent a user from liking the same book or creating duplicate shelf entries for a book.

At startup, the seeder creates the Admin role and a bootstrap admin account if needed. It adds the sample authors and books only when the catalog is empty. **The bootstrap admin credentials are hard-coded in the seeder: replace or remove them before deploying, and do not rely on them for a public instance.**

## ⚙️ Configuration notes

- Set `MaintenanceMode` to `true` in configuration to enable the maintenance page for non-admin visitors.
- Account registration does not require confirmed email with the current Identity configuration. Configure a real email sender and review account settings before production use.
- External identity providers are not configured by default.

## 📌 Current scope

- Each book is associated with one author.
- Reading status is stored per user and book; there is no separate consolidated “my shelf” page at this time.
- The admin area currently provides comment moderation, not catalog editing.
- Deployment-specific security hardening, secret management, backups, monitoring, and operational setup remain the responsibility of the deployment.
