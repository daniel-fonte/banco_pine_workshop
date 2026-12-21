# Design

## Context

See `proposal.md` (Why, Context) for motivation and `specs/course-registration/spec.md` for the required behavior.

Relevant current state:
- All four projects are empty except for `SqliteConnectionFactory` (returns an opened `DbConnection`) and the DI entry points `AddApplication()` / `AddInfrastructure()`.
- The connection string enables foreign keys. Nothing creates the schema yet.
- Project rules: depend on contracts rather than concrete classes; ordering and grouping logic lives in SQL queries; data follows normal forms; crucial writes use transactions; no new libraries without approval. NUnit, Moq and the removal of xUnit have been approved; no slug library is used.

## Goals / Non-Goals

**Goals:**
- A reusable layering pattern (entity, value objects, use case, repository, menu) for later features.
- Course code generation as a pure Domain function, fully unit-testable.
- An idempotent schema initializer that later features extend by adding scripts.

**Non-Goals:**
- A migrations framework (versions table, rollback scripts).
- Unit tests for the console UI; it stays thin and is checked manually.
- Handling concurrent writers beyond database constraints. This is a single-user console app.

## Decisions

### D1. Domain model

- `Course` entity, created through a factory `Course.Create(...)` that validates its inputs and receives an already resolved `CourseCode`. It exposes `Id`, `Code`, `Name`, `EducationLevel`, `DurationInPeriods`, `PeriodType`, `Description`, `IsActive` and `CreatedAt`.
- `CourseName` value object: it trims the input and enforces "required" and "≤ 100 characters". It exposes `Value` and `Normalized` (uppercase, accents removed, inner whitespace collapsed), and `Normalized` is used for duplicate detection.
- `CourseCode` value object:
  - `CourseCode.Generate(CourseName name, int year)` builds the base code. It removes accents (`string.Normalize(FormD)` and drops non-spacing marks), splits on whitespace, keeps words with at least one letter that are not connectives, and then takes the initials, or the first three letters when only one word remains.
  - `WithSequence(int n)` returns `BASE-n`.
  - The connective list is a private static set inside the value object.
- `EducationLevel` and `PeriodType` are enums whose numeric values match the seeded lookup-table ids.
- The Domain exceptions all inherit from a `DomainException` base: `InvalidCourseNameException`, `InvalidCourseDurationException`, `InvalidEducationLevelException` and `DuplicateCourseException`. Each one is unit-tested.

*Alternatives:* a single generic validation exception, which is simpler but makes tests and console messages less precise. A separate `ICourseCodeGenerator` service is unnecessary because the rule has no dependencies.

### D2. Use case and contracts

`ICreateCourseUseCase` / `CreateCourseUseCase.ExecuteAsync(CreateCourseInput)` returns `CreateCourseOutput` (Id, Code, Name). Its flow:

```
CourseName.Create(input.Name)                 -> validation
repo.ExistsByNormalizedNameAsync(normalized)  -> DuplicateCourseException
baseCode = CourseCode.Generate(name, timeProvider.GetLocalNow().Year)
highest  = repo.GetHighestCodeSequenceAsync(baseCode)   // null | 1 | N
code     = highest is null ? baseCode : baseCode.WithSequence(highest + 1)
course   = Course.Create(name, level, duration, periodType, description, code, now)
id       = repo.AddAsync(course)
```

- `ICourseRepository` lives in `Domain/Repositories`.
- `TimeProvider` (built into .NET) is injected, and `AddApplication()` registers `TimeProvider.System`. Tests use a `Mock<TimeProvider>` or a fixed subclass. Wall-clock time is never used in tests.

### D3. Code suffix computed in SQL

Following the rule that this kind of logic runs in queries, the highest sequence comes from one statement:

```sql
SELECT MAX(CASE WHEN code = @BaseCode THEN 1
                ELSE CAST(SUBSTR(code, LENGTH(@BaseCode) + 2) AS INTEGER) END)
FROM course
WHERE code = @BaseCode OR code LIKE @BaseCode || '-%';
```

It returns `NULL` when the base code is free. There is no course deletion, so "highest + 1" never reuses a code.

*Alternative:* loading all matching codes and computing the result in C#. That was rejected under the project rule.

### D4. Schema and normalization

```
education_level (id INTEGER PK, name TEXT NOT NULL UNIQUE)          -- seeded
period_type     (id INTEGER PK, name TEXT NOT NULL UNIQUE)          -- seeded
course (
  id                  INTEGER PRIMARY KEY AUTOINCREMENT,
  code                TEXT NOT NULL UNIQUE,
  name                TEXT NOT NULL,
  normalized_name     TEXT NOT NULL UNIQUE,
  education_level_id  INTEGER NOT NULL REFERENCES education_level(id),
  duration_in_periods INTEGER NOT NULL CHECK (duration_in_periods > 0),
  period_type_id      INTEGER NOT NULL REFERENCES period_type(id),
  description         TEXT NULL,
  is_active           INTEGER NOT NULL DEFAULT 1,
  created_at          TEXT NOT NULL
)
```

- Lookup tables keep level and period names out of `course`, which satisfies the normal forms.
- `normalized_name` is derived data. It is kept deliberately because SQLite cannot build a unique index on an accent-stripped expression without a custom function.
- `AddAsync` runs the `INSERT` inside a transaction and returns `last_insert_rowid()`. A `UNIQUE` violation on `code` or `normalized_name` is translated into `DuplicateCourseException`.

### D5. Schema initializer

- `IDatabaseInitializer.InitializeAsync()` lives in Application `Abstractions`, and `SqlScriptDatabaseInitializer` implements it in Infrastructure.
- Scripts are **embedded resources** in `Persistence/Scripts/`, named `001_create_lookup_tables.sql`, `002_seed_lookup_tables.sql` and `003_create_course.sql`. They run in file-name order inside one transaction.
- Every script is idempotent (`CREATE TABLE IF NOT EXISTS`, `INSERT OR IGNORE`), so the initializer can run on every startup.

*Alternative:* a migrations library (DbUp, FluentMigrator). It was not approved and is too much for the current needs.

### D6. Console

- `Program.cs` runs `IDatabaseInitializer`, then resolves `MainMenu` and runs it until the user exits.
- `MainMenu` has two options: 1, Register course; 0, Exit.
- `CourseMenu` reads the inputs, re-prompts on non-numeric input, calls `ICreateCourseUseCase`, and catches `DomainException` to show its message.
- `CourseView` prints the result.
- Menus are registered in the ConsoleApp's DI.

### D7. Testing

- All three test projects move from xUnit to NUnit + NUnit3TestAdapter + Moq. Versions are pinned in `Directory.Packages.props`, and the global `Using` changes to `NUnit.Framework`.
- Domain: one test file per Domain method (for example `CourseCodeGenerateTests`, `CourseNameCreateTests`, `CourseCreateTests`). Each fixture and test case gets a `[Category("<Type>.<Method>")]`. The tests follow AAA and use `[TestCase]` rows for boundaries (instead of lazy copies) and one behavior per test.
- Application: `CreateCourseUseCase` is tested with `Mock<ICourseRepository>` and a fixed `TimeProvider`.
- Infrastructure: integration tests run against a temporary SQLite file per test, created through the initializer. They cover the suffix query, unique constraints and the seeds.
- Stryker.NET is installed as a local tool (`.config/dotnet-tools.json`) so the `verify-tests-and-mutation` lifecycle action can run.

## Risks / Trade-offs

- [Two inserts compute the same suffix at the same time] → `UNIQUE(code)` rejects the second insert, which surfaces as a domain error. This is acceptable for a single-user console app.
- [The connective list misses a word, e.g. "pelo"] → the list sits in one place and is covered by `[TestCase]` rows, so extending it is a one-line change plus a test.
- [`normalized_name` drifts from `name`] → it is always computed by `CourseName` and is never set independently.
- [Switching test frameworks breaks the existing setup] → there are no tests yet, so only package references and usings change.
- [Embedded scripts are forgotten when new ones are added] → the initializer test asserts that every expected table exists.

## Migration Plan

There is no existing data. The initializer creates the schema on first run. To roll back, delete `basic_school_system.db`.
