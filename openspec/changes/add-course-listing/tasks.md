# Tasks

References: `specs/course-listing/spec.md` (behavior), `design.md` (D1–D5), `test_plan.md` (tests).

Work on a `feature/add-course-listing` branch.

## 1. Domain Tasks — Chunk 1: Hydration

- [x] 1.1 Implement `CourseCode.Restore` (D1) and add `CourseCodeRestoreTests`, tagged `[Category("CourseCode.Restore")]`, with the cases in the test plan. Verify that the Domain tests pass. Commit: `feat(domain): restore stored course codes`
- [x] 1.2 Implement `Course.Restore` (D1), keeping the behavior of `Course.Create`, and add `CourseRestoreTests`, tagged `[Category("Course.Restore")]`, with the cases in the test plan. Verify that the new tests and the existing `CourseCreateTests` pass. Commit: `feat(domain): restore stored courses`

## 2. Infrastructure Tasks — Chunk 2: Course repository

- [x] 2.1 Declare `ICourseRepository.ListAsync` and implement it in `CourseRepository` with the D3 query and hydration, in the same task so that the solution keeps building. Mention entity hydration in `ARCHITECTURE.md` (section 3.4). Verify that `dotnet build BasicSchoolSystem.slnx` succeeds; the query itself is exercised in 4.1. Commit: `feat(infrastructure): list stored courses`

## 3. Application Tasks — Chunk 3: ListCourses use case

- [x] 3.1 Create the `CourseListItem` DTO, `IListCoursesUseCase` and `ListCoursesUseCase` (D2). Add `ListCoursesUseCaseTests`, tagged `[Category("ListCoursesUseCase.ExecuteAsync")]`, with the cases in the test plan. Verify that the new tests pass. Commit: `feat(application): implement ListCourses use case`
- [ ] 3.2 Register `IListCoursesUseCase` in `AddApplication()` (D5) and add `AddApplication_ResolvesListCoursesUseCase` to `DependencyInjectionTests`. Verify that the Application tests pass. Commit: `feat(application): register ListCourses use case`

## 4. Infrastructure Tasks — Chunk 4: Console

- [ ] 4.1 Add `CourseView.ShowList`, `CourseMenu.ListAsync` and the `2 - List courses` option in `MainMenu` (D4). Verify by running the three steps of the manual functional check in the test plan from an empty temporary folder. Commit: `feat(console): add course listing menu`

## 5. Integration check

- [ ] 5.1 Run only the suites that cover the new code: `dotnet test BasicSchoolSystem.slnx --filter "TestCategory=CourseCode.Restore|TestCategory=Course.Restore|TestCategory=ListCoursesUseCase.ExecuteAsync|TestCategory=DependencyInjection.AddApplication"`. Then run `openspec validate add-course-listing --strict`. Verify that both pass. Commit any fixes: `chore: final verification for course listing`

## Workflow follow-up

- After apply completes, the `verify-tests-and-mutation` lifecycle action runs the full test suite and Stryker.NET.
- Archive the change once review is satisfied.
