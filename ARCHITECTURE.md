# Architecture Overview
This document serves as a critical, living template designed to equip agents with a rapid and comprehensive understanding of the codebase's architecture, enabling efficient navigation and effective contribution from day one. Update this document as the codebase evolves.

## 1. Project Structure
This section provides a high-level overview of the project's directory and file structure, categorised by architectural layer or major functional area. It is essential for quickly navigating the codebase, locating relevant files, and understanding the overall organization and separation of concerns.


```text
basic_school_system/
├── src/                                        # Source code (Clean Architecture, .NET 10)
│   ├── BasicSchoolSystem.Domain/               # Domain core — no references to other projects
│   │   ├── Entities/                           # Business entities
│   │   ├── ValueObjects/                       # Immutable value objects
│   │   ├── Repositories/                       # Repository interfaces (contracts)
│   │   └── Exceptions/                         # Domain exceptions
│   ├── BasicSchoolSystem.Application/          # Use cases — depends on Domain
│   │   ├── Abstractions/                       # Interfaces for services the use cases rely on
│   │   ├── DTOs/                               # Data transfer objects (input/output)
│   │   ├── UseCases/                           # Use case implementations
│   │   └── DependencyInjection.cs              # Registers the Application layer services
│   ├── BasicSchoolSystem.Infrastructure/       # Data access (Dapper + SQLite) — depends on Application
│   │   ├── Persistence/
│   │   │   ├── Repositories/                   # Implementations of the Domain repositories
│   │   │   ├── Scripts/                        # SQL scripts (schema creation, seed data)
│   │   │   ├── IDbConnectionFactory.cs         # Connection factory abstraction
│   │   │   └── SqliteConnectionFactory.cs      # SQLite implementation of the connection factory
│   │   └── DependencyInjection.cs              # Registers the Infrastructure layer services
│   └── BasicSchoolSystem.ConsoleApp/           # Console UI (entry point) — depends on Application and Infrastructure
│       ├── Menus/                              # Console menus and navigation
│       ├── Views/                              # Rendering/display of data in the console
│       ├── appsettings.json                    # Configuration (SQLite connection string)
│       └── Program.cs                          # Generic Host and DI bootstrap
├── tests/                                      # Automated tests (NUnit + Moq)
│   ├── BasicSchoolSystem.Domain.Tests/         # Domain unit tests
│   ├── BasicSchoolSystem.Application.Tests/    # Use case unit tests
│   └── BasicSchoolSystem.Infrastructure.Tests/ # Integration tests against SQLite
├── .config/dotnet-tools.json                   # Local .NET tools (Stryker.NET)
├── docs/                                       # Project documentation
├── openspec/                                   # Specifications and changes (OpenSpec)
│   ├── specs/                                  # Current specifications
│   ├── changes/                                # Change proposals (archive/ = completed)
│   └── config.yaml                             # OpenSpec configuration
├── BasicSchoolSystem.slnx                      # .NET solution
├── Directory.Build.props                       # Shared MSBuild properties (TargetFramework, etc.)
├── Directory.Packages.props                    # Central NuGet package versions
├── global.json                                 # Pinned .NET SDK version
├── .editorconfig                               # Code style rules
├── .gitignore                                  # Files ignored by Git
├── README.md                                   # Overview and quick start
└── ARCHITECTURE.md                             # This document
```

**Layer dependencies:** `ConsoleApp → Application + Infrastructure`, `Infrastructure → Application`, `Application → Domain`. `Domain` references no other project.

## 2. High-Level System Diagram
Provide a simple block diagram (e.g., a C4 Model Level 1: System Context diagram, or a basic component diagram) or a clear text-based description of the major components and their interactions. Focus on how data flows, services communicate, and key architectural boundaries.
 
[User] <--> [Frontend Application] <--> [Backend Service 1] <--> [Database 1]
                                    |
                                    +--> [Backend Service 2] <--> [External API]                           

## 3. Core Components

The system is a single-process .NET 10 console application split into four projects, following Clean Architecture. Dependencies point inward: the outer layers know the inner ones, never the reverse.

### 3.1. Presentation — Console App

Name: `BasicSchoolSystem.ConsoleApp`

Description: Entry point of the system and its only user interface. `Program.cs` builds a .NET Generic Host (`Host.CreateApplicationBuilder`), loads `appsettings.json` from the executable's directory and registers the services of the other layers through `AddApplication()` and `AddInfrastructure(configuration)`. At startup it runs `IDatabaseInitializer` to create the schema, then runs `MainMenu` until the user exits. Menus (`Menus/`) handle user navigation and input; views (`Views/`) render data in the terminal. This layer calls Application use cases and must not access the database directly.

Technologies: C# / .NET 10, Microsoft.Extensions.Hosting (Generic Host, DI, configuration).

Deployment: Run locally with `dotnet run --project src/BasicSchoolSystem.ConsoleApp`, or as a published console executable.

### 3.2. Application Layer

Name: `BasicSchoolSystem.Application`

Description: Holds the use cases (`UseCases/`) that orchestrate the system's operations, the DTOs (`DTOs/`) exchanged with the presentation layer and the interfaces (`Abstractions/`) for services that the use cases need but that are implemented elsewhere. `DependencyInjection.AddApplication()` registers its services. Depends only on Domain.

Technologies: C# / .NET 10, Microsoft.Extensions.DependencyInjection.Abstractions.

Deployment: Class library loaded by the console app.

### 3.3. Domain Layer

Name: `BasicSchoolSystem.Domain`

Description: Core business model: entities (`Entities/`), value objects (`ValueObjects/`), domain exceptions (`Exceptions/`) and repository contracts (`Repositories/`). It has no project or package dependencies, so business rules can be tested in isolation.

Technologies: C# / .NET 10 (no external packages).

Deployment: Class library loaded by the console app.

### 3.4. Infrastructure Layer

Name: `BasicSchoolSystem.Infrastructure`

Description: Implements persistence. `DependencyInjection.AddInfrastructure()` reads the `DefaultConnection` connection string (throwing `InvalidOperationException` if it is missing) and registers `SqliteConnectionFactory` as the singleton `IDbConnectionFactory`. The factory returns an already opened `DbConnection`, which the caller must dispose. Repository implementations (`Persistence/Repositories/`) use Dapper over these connections and implement the Domain repository interfaces. Stored rows are read into private row classes and hydrated into complete entities through the Domain `Restore` factories (`Course.Restore`, `CourseCode.Restore`), which keep the stored values unchanged; new entities still go through `Create`. Schema scripts live in `Persistence/Scripts/`.

Technologies: C# / .NET 10, Dapper, Microsoft.Data.Sqlite, Microsoft.Extensions.Configuration.Abstractions.

Deployment: Class library loaded by the console app.

## 4. Data Stores

### 4.1. Relational Database

Name: Primary school database

Type: SQLite (file-based, accessed through Microsoft.Data.Sqlite and Dapper)

Purpose: Stores all persistent data of the system. The database is a local file, `basic_school_system.db`, set in `appsettings.json` under `ConnectionStrings:DefaultConnection` (`Data Source=basic_school_system.db;Foreign Keys=True`). Foreign key enforcement is turned on in the connection string. The relative path is resolved against the process's working directory.

Key Schemas/Collections:

| Table | Columns | Notes |
| --- | --- | --- |
| `education_level` | `id` INTEGER PK, `name` TEXT NOT NULL UNIQUE | Seeded lookup: 1 Fundamental, 2 Médio, 3 Técnico, 4 Superior. Ids match the Domain enum `EducationLevel`. |
| `period_type` | `id` INTEGER PK, `name` TEXT NOT NULL UNIQUE | Seeded lookup: 1 Year, 2 Semester. Ids match the Domain enum `PeriodType`. |
| `course` | `id` INTEGER PK AUTOINCREMENT, `code` TEXT NOT NULL UNIQUE, `name` TEXT NOT NULL, `normalized_name` TEXT NOT NULL UNIQUE, `education_level_id` INTEGER NOT NULL FK → `education_level`, `duration_in_periods` INTEGER NOT NULL CHECK (> 0), `period_type_id` INTEGER NOT NULL FK → `period_type`, `description` TEXT NULL, `is_active` INTEGER NOT NULL DEFAULT 1, `created_at` TEXT NOT NULL (ISO 8601) | `code` is generated by the Domain (`EM2026`, `EM2026-2`). `normalized_name` (uppercase, no accents, single spaces) enforces duplicate prevention. |

Schema initialization: the scripts in `src/BasicSchoolSystem.Infrastructure/Persistence/Scripts/` are embedded resources (`001_create_lookup_tables.sql`, `002_seed_lookup_tables.sql`, `003_create_course.sql`). At startup, `Program.cs` runs `IDatabaseInitializer` (implemented by `SqlScriptDatabaseInitializer`), which executes every script in file-name order inside one transaction. All scripts are idempotent (`CREATE TABLE IF NOT EXISTS`, `INSERT OR IGNORE`), so they run on every start; to change the schema, add a new numbered script. There is no migrations framework or rollback: to reset, delete `basic_school_system.db`.

### 4.2. Other Stores

None. The system uses no cache, message queue or file storage beyond the SQLite database.

## 5. External Integrations / APIs

This project has no external integration

## 6. Deployment & Infrastructure

This project has no Infraestructure and Deployment

## 7. Security Considerations

(Highlight any critical security aspects, authentication mechanisms, or data encryption practices.)

Authentication: [e.g., OAuth2, JWT, API Keys]

Authorization: [e.g., RBAC, ACLs]

Data Encryption: [e.g., TLS in transit, AES-256 at rest]

Key Security Tools/Practices: [e.g., WAF, regular security audits]

## 8. Development & Testing Environment

Local Setup Instructions: install the .NET SDK pinned in `global.json`, then run `dotnet tool restore` to install the local tools.

Testing Frameworks: NUnit (with NUnit3TestAdapter) and Moq for test doubles. Run all tests with `dotnet test BasicSchoolSystem.slnx`.

Code Quality Tools: Stryker.NET (mutation testing, local tool in `.config/dotnet-tools.json`), run with `dotnet stryker --solution BasicSchoolSystem.slnx --reporter html --reporter progress`; reports go to `StrykerOutput/<timestamp>/reports/`. SonarQube.

## 9. Future Considerations / Roadmap

(Briefly note any known architectural debts, planned major changes, or significant future features that might impact the architecture.)

## 10. Project Identification

Project Name: BasicSchoolSystem

Repository URL: [Insert Repository URL]

Primary Contact/Team: Daniel Nunes

Date of Last Update: 2026-12-21

## 11. Glossary / Acronyms

Define any project-specific terms or acronyms.)

[Acronym]: [Full Definition]

[Term]: [Explanation]