# Proposal: Add Course Registration

## Why

The school needs to register its courses (long-running programs such as "Ensino Médio" or "Análise e Desenvolvimento de Sistemas") before any grade, class or enrollment feature can exist. The codebase is still an empty Clean Architecture skeleton, so this is also the first vertical slice: it sets the patterns every later feature will follow.

## Context

- A **course** is a program that will later group grades, classes and subjects. It is permanent; yearly variation belongs to classes, not to courses.
- The solution has no entities, use cases, menus or tables yet. `Program.cs` builds the host but runs nothing, and no mechanism executes the SQL scripts in `Persistence/Scripts/`.
- Test projects reference xUnit, while the testing guide and architecture document expect NUnit and Moq.

## What Changes

- New `Course` entity and `CourseCode` value object in the Domain, with validation rules.
- Automatic course code generation from the course name and the creation year:
  - two or more relevant words: the initial of each word, ignoring Portuguese connectives (e, de, da, do, das, dos, em, ...) — "Análise e Desenvolvimento de Sistemas" → `ADS2026`;
  - a single relevant word: its first three letters, or all of them if shorter — "Administração" → `ADM2026`;
  - uppercase, accents removed, followed by the creation year.
- Code collisions resolved with a sequential suffix: `EM2026`, `EM2026-2`, `EM2026-3`.
- Duplicate courses rejected by name, compared ignoring case and accents.
- `CreateCourse` use case, `ICourseRepository` contract and a Dapper/SQLite implementation.
- `course` and `education_level` tables, plus a schema initializer that runs the SQL scripts at startup.
- Console main menu with a "Register course" option.
- **BREAKING (tests only)**: test projects move from xUnit to NUnit and add Moq.

## Capabilities

### New Capabilities
- `course-registration`: registering a course, including validation, automatic code generation, collision handling and duplicate detection.

### Modified Capabilities
- None.

## Options Considered

1. **User-typed code** — flexible, but inconsistent and error-prone.
2. **Slug of the full name** (`Slugify.Core`) — unique and simple, but produces `analise-e-desenvolvimento-de-sistemas`, not the short code the school uses.
3. **First three letters + year** — collides often ("Ensino Médio" and "Ensino Fundamental" both give `ENS2026`).
4. **Initials of relevant words + year, generated in the Domain** — short, meaningful and testable without external libraries.

For collisions: **reject** (blocks legitimate distinct courses such as "Engenharia Mecânica" vs "Ensino Médio") or **sequential suffix**.

## Decision

Option 4, with sequential suffixes on collision. Code uniqueness and duplicate prevention are separate rules: the code is always made unique, and duplicates are prevented by a unique normalized name. The creation year comes from `TimeProvider` (built into .NET), so tests can fix the clock. No slug library is added.

## Consequences

- The Domain stays free of external dependencies; code generation is a pure function, fully unit-testable.
- The first use of the database requires a schema initializer, which later features will reuse.
- Test projects adopt NUnit + Moq; `README.md` and `ARCHITECTURE.md` must be updated to match.
- A codes-with-suffix query is needed in the repository, since ordering and grouping logic must live in SQL.

## Trade-offs

- Suffixed codes (`EM2026-2`) carry less meaning than the base code.
- The connective list is a fixed rule in code; new exceptions require a code change.
- Two concurrent registrations could compute the same suffix; the `UNIQUE` constraint and a transaction protect integrity at the cost of a possible retry/error.

## Related

- `ARCHITECTURE.md`, `docs/IMPLEMENTATION-GUIDE.md`, `docs/TESTING-GUIDE.md`.
- The `verify-tests-and-mutation` lifecycle action requires Stryker.NET, which is not yet installed as a tool.

## Out of Scope

- Listing, searching, editing, deactivating or deleting courses.
- Grades, classes, subjects and enrollments.
- Managing education levels through the UI (they are seeded).
- A migrations framework beyond running ordered SQL scripts.

## Impact

- **Domain**: `Entities/Course`, `ValueObjects/CourseCode`, `ValueObjects/EducationLevel`, `Exceptions/*`, `Repositories/ICourseRepository`.
- **Application**: `UseCases/CreateCourse`, `DTOs/CreateCourseInput|Output`, DI registration, `TimeProvider`.
- **Infrastructure**: `CourseRepository`, SQL scripts, schema initializer.
- **ConsoleApp**: `Program.cs` run loop, `Menus/MainMenu`, `Menus/CourseMenu`, `Views/CourseView`.
- **Dependencies**: add NUnit, NUnit3TestAdapter, Moq; remove xUnit packages.
