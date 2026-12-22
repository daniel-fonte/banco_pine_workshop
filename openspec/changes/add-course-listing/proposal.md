# Proposal: Add Course Listing

## Why

Courses can be registered but never seen again: after registration, the generated code is shown once and there is no way to consult it. The school needs to see which courses exist and what their codes are.

## Context

- `course-registration` is the only existing capability. Listing was explicitly out of its scope.
- "Course" is used here as in the `course-registration` spec: any long-running program, including Fundamental and Médio levels.
- The `course` table already holds everything the listing shows, so no schema change is needed.
- Nothing in the system deactivates a course yet, so every course is currently active.

## What Changes

- New "List courses" option in the console main menu.
- The listing shows the code, name, education level, duration with its period type, and status of every course, in alphabetical order.
- A message is shown when there are no courses.
- Stored courses can be loaded back as `Course` entities (hydration), keeping their original code, status and creation date.
- New `ListCourses` use case, which loads the entities through the course repository and returns display data.

## Capabilities

### New Capabilities
- `course-listing`: viewing the registered courses, including the displayed data, the order and the empty result.

### Modified Capabilities
- None.

## Options Considered

1. **Read-only query returning a DTO**: a dedicated contract in the Application layer, implemented with SQL in Infrastructure.
2. **Rebuild `Course` entities through `ICourseRepository`**: a single data-access contract, but `Course` and `CourseCode` can only be created for new courses today, so the Domain needs new entry points to restore stored ones.

For scope: a **plain listing**, or a listing with **filters** (such as education level).

## Decision

Option 2, with a plain listing. Courses are always read through their entity, so there is one representation of a course and one data-access contract. Filters are left out because no current need justifies them.

## Consequences

- The Domain gains a way to restore a stored `Course`, separate from creating a new one.
- `ICourseRepository` remains the only data-access contract for courses.
- Future edit or deactivate features can reuse the hydration.

## Trade-offs

- The listing loads fields it does not show, such as the description, because it builds complete entities.
- Restoring does not check the duration, education level and period type rules again; it relies on the database constraints.
- All courses are loaded and printed at once. This suits the small number of courses a school offers, but would need pagination if that changed.
- The project has unit tests only, so the SQL and the console output are checked manually.

## Related

- `openspec/specs/course-registration/spec.md`
- `ARCHITECTURE.md`, `docs/IMPLEMENTATION-GUIDE.md`, `docs/TESTING-GUIDE.md`

## Out of Scope

- Filtering, searching, pagination and user-selected ordering.
- A course details screen, including the description and creation date.
- Editing, deactivating or deleting courses.
- Infrastructure tests.

## Impact

- **Domain**: `Course` and `CourseCode` (restore stored values), `ICourseRepository` (list courses).
- **Application**: `DTOs/CourseListItem`, `UseCases/ListCourses`, DI registration.
- **Infrastructure**: `CourseRepository`.
- **ConsoleApp**: `MainMenu`, `CourseMenu`, `CourseView`.
- **Documentation**: `ARCHITECTURE.md`.
- **Dependencies and schema**: no changes.
