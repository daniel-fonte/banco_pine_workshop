# Design

## Context

See `proposal.md` for motivation and `specs/course-listing/spec.md` for the required behavior.

Current state that shapes the approach:
- `Course` has a private constructor, `Course.Create` always sets `IsActive = true`, and `CourseCode` can only be generated from a name and a year. A stored course cannot be rebuilt as an entity.
- `ICourseRepository` is the only data-access contract for courses and is already registered.
- `course.normalized_name` is uppercase, accent-free and `UNIQUE`.
- `CourseView` already holds the display labels for education levels and period types.
- Project rule: sorting is done in database queries, never in code.

## Goals / Non-Goals

**Goals:**
- Load stored courses as complete `Course` entities, in a way later features can reuse.
- One source for display labels.

**Non-Goals:**
- Loading a single course by id or code.
- A generic query, filter or pagination abstraction.

## Decisions

### D1. Hydration in the Domain

Two factories restore stored data, separate from the ones that create new data:

- `Course.Restore(id, code, name, educationLevel, durationInPeriods, periodType, description, isActive, createdAt)` returns a course with exactly the stored values, including `Id`, `IsActive` and `CreatedAt`. The private constructor receives `id` and `isActive`; `Course.Create` passes `0` and `true`, so its behavior does not change.
- `CourseCode.Restore(value)` keeps the stored code as `Value` and takes the part before the first `-` as `BaseCode` (`EM2026-2` gives `EM2026`). Generated base codes contain only letters and digits, so the split is unambiguous. An empty value is rejected with `ArgumentException`.

`CourseName` needs no new factory: `CourseName.Create` on a stored name gives the same value and normalized form.

`Course.Restore` rejects a null code or name, but does not check the duration, education level and period type rules again. The database already guarantees them, and courses stored under older rules stay readable if a rule becomes stricter.

*Alternatives:* reusing `Course.Create` would reset the status to active and lose the id. Letting Dapper fill the entity through reflection would tie the Domain's private members to column names. A read contract returning a DTO directly would avoid hydration, but was rejected in the proposal.

### D2. Use case

`IListCoursesUseCase` / `ListCoursesUseCase` in `Application/UseCases/ListCourses` exposes `ExecuteAsync(CancellationToken)`, which returns `IReadOnlyList<CourseListItem>`. It calls `ICourseRepository.ListAsync` and maps each `Course` to a `CourseListItem`, keeping the order received.

`CourseListItem` is a sealed record in `Application/DTOs` with `Code`, `Name`, `EducationLevel`, `DurationInPeriods`, `PeriodType` and `IsActive`.

*Alternative:* returning `Course` to the console. Rejected because use cases exchange DTOs with the presentation layer, as `CreateCourseUseCase` does.

### D3. Repository

`ICourseRepository` gains:

```csharp
/// <summary>All courses, in ascending order of normalized name.</summary>
Task<IReadOnlyList<Course>> ListAsync(CancellationToken cancellationToken = default);
```

`CourseRepository` implements it with:

```sql
SELECT id                  AS Id,
       code                AS Code,
       name                AS Name,
       education_level_id  AS EducationLevelId,
       duration_in_periods AS DurationInPeriods,
       period_type_id      AS PeriodTypeId,
       description         AS Description,
       is_active           AS IsActive,
       created_at          AS CreatedAt
FROM course
ORDER BY normalized_name;
```

- Ordering by `normalized_name` ignores case and accents. Ordering by `name` would place "Água" after "Zootecnia". Because the column is unique, the order is always deterministic.
- Dapper reads into a private row class with settable properties, and each row is turned into an entity with `Course.Restore`. A positional record would not work, because SQLite returns integers as `Int64`, which does not match `int` and `bool` constructor parameters.
- `created_at` is read as text and parsed with the same round-trip format (`"O"`, invariant culture) used to store it.
- No lookup-table join is needed: the ids match the Domain enums.
- A single read needs no explicit transaction.

### D4. Console

- `MainMenu` gains option `2 - List courses`; `1` and `0` keep their meaning.
- `CourseMenu` receives `IListCoursesUseCase` and gains `ListAsync`, which calls the use case and passes the result to the view.
- `CourseView` gains `ShowList`. It prints a header and one row per course with the columns Code, Name, Level, Duration and Status, or "No courses registered." when the list is empty. Column widths follow the longest value, so names of up to 100 characters are not cut.
- Duration is shown as the number followed by the period type label, such as `3 (Year)`, which avoids pluralization rules.
- Level and period labels come from the existing option arrays in `CourseView`.

### D5. Registration

`AddApplication()` registers the use case as transient, matching `CreateCourseUseCase`. `AddInfrastructure()` does not change, because `ICourseRepository` is already registered.

## Risks / Trade-offs

- [`Restore` is used to create new courses, bypassing validation] → Its documentation states that it is only for stored data; new courses go through `Create`.
- [Data edited outside the application is invalid] → The `CHECK`, `NOT NULL` and foreign key constraints reject invalid durations, levels and period types.
- [Long names wrap on narrow terminals] → Accepted; no data is lost.
- [The full table is loaded at once] → Accepted for the expected number of courses; pagination can be added to the repository contract later.
- [A new enum value without a label breaks the display] → Labels stay in one place, next to the options shown at registration.
