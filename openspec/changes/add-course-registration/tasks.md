# Tasks

References: `specs/course-registration/spec.md` (behavior), `design.md` (D1–D7).

## 1. Infrastructure Tasks — Chunk 1: Test tooling

- [x] 1.1 In `Directory.Packages.props`, replace the xUnit package versions with NUnit, NUnit3TestAdapter and Moq. Update the three test `.csproj` files to reference them, and change the global `Using` from `Xunit` to `NUnit.Framework`. Verify that `dotnet build BasicSchoolSystem.slnx` succeeds and `dotnet test BasicSchoolSystem.slnx` runs with zero tests and no errors. Commit: `chore(tests): switch test projects to NUnit and Moq`
- [x] 1.2 Install Stryker.NET as a local tool (`dotnet new tool-manifest`, `dotnet tool install dotnet-stryker`). Verify that `dotnet stryker --version` prints a version. Commit: `chore(tools): add Stryker.NET local tool`
- [x] 1.3 Update `README.md` and `ARCHITECTURE.md` (sections 1 and 8) to say NUnit + Moq and to document the Stryker command. Verify that the documented `dotnet test` command runs as written. Commit: `docs: align testing stack documentation`

## 2. Domain Tasks — Chunk 2: Exceptions and enums

- [x] 2.1 Create the `DomainException` base and `InvalidCourseNameException`, `InvalidCourseDurationException`, `InvalidEducationLevelException` and `DuplicateCourseException` in `Domain/Exceptions`. Add one unit test file per exception that checks its message and its `DomainException` base type. Verify that the Domain tests pass. Commit: `feat(domain): add course domain exceptions`
- [x] 2.2 Create the `EducationLevel` (Fundamental=1, Medio=2, Tecnico=3, Superior=4) and `PeriodType` (Year=1, Semester=2) enums in `Domain/ValueObjects`. Verify that the project builds. Commit: `feat(domain): add education level and period type`

## 3. Domain Tasks — Chunk 3: CourseName

- [x] 3.1 Implement `CourseName.Create`: trim the input, require a value, and allow at most 100 characters. Add `CourseNameCreateTests` with `[Category("CourseName.Create")]`, using `[TestCase]` rows for empty/whitespace, 100 vs 101 characters and trimming. Verify that the tests pass. Commit: `feat(domain): add CourseName value object`
- [x] 3.2 Implement `CourseName.Normalized` (uppercase, accents removed, inner whitespace collapsed). Add `CourseNameNormalizedTests` (`"ENSINO MEDIO"` equals `"Ensino  Médio"`). Verify that the tests pass. Commit: `feat(domain): add CourseName normalization`

## 4. Domain Tasks — Chunk 4: CourseCode

- [x] 4.1 Implement `CourseCode.Generate(CourseName, int year)` following the spec's multi-word, single-word and relevant-word rules (D1). Add `CourseCodeGenerateTests` with `[Category("CourseCode.Generate")]`, using rows for `ADS2026`, `TI2026`, `ADM2026`, `TI` → `TI2026`, `GRH2026`, connectives in mixed case, and the rejection of `"de e 123"`. Verify that the tests pass. Commit: `feat(domain): generate course code from name and year`
- [x] 4.2 Implement `CourseCode.WithSequence(int)`, which returns `BASE-n` and rejects `n < 2`. Add `CourseCodeWithSequenceTests`. Verify that the tests pass. Commit: `feat(domain): add course code sequence suffix`

## 5. Domain Tasks — Chunk 5: Course entity and repository contract

- [x] 5.1 Implement the `Course.Create` factory (duration > 0, a defined education level and period type, optional description, `IsActive = true`, `CreatedAt`). Add `CourseCreateTests` with `[Category("Course.Create")]`, one behavior per test. Verify that the tests pass. Commit: `feat(domain): add Course entity`
- [x] 5.2 Declare `ICourseRepository` (`ExistsByNormalizedNameAsync`, `GetHighestCodeSequenceAsync`, `AddAsync`) in `Domain/Repositories`. Verify that the project builds. Commit: `feat(domain): add course repository contract`

## 6. Application Tasks — Chunk 6: CreateCourse use case

- [x] 6.1 Create the `CreateCourseInput` and `CreateCourseOutput` DTOs, the `ICreateCourseUseCase` interface and the `IDatabaseInitializer` abstraction. Verify that the project builds. Commit: `feat(application): add create course contracts`
- [x] 6.2 Implement `CreateCourseUseCase` following the D2 flow, using the injected `TimeProvider`. Add unit tests with `Mock<ICourseRepository>` and a fixed `TimeProvider`: successful registration returns `EM2026`, a duplicate name throws and never calls `AddAsync`, a highest sequence of `null` gives the base code, `1` gives `-2` and `2` gives `-3`, and the year follows the provider (`EM2027`). Verify that the Application tests pass. Commit: `feat(application): implement CreateCourse use case`
- [x] 6.3 Register `ICreateCourseUseCase` and `TimeProvider.System` in `AddApplication()`. Add a unit test that resolves `ICreateCourseUseCase` from a `ServiceCollection` with a mocked repository. Verify that the test passes. Commit: `feat(application): register course services`

## 7. Infrastructure Tasks — Chunk 7: Schema and initializer

- [x] 7.1 Add the embedded scripts `001_create_lookup_tables.sql`, `002_seed_lookup_tables.sql` and `003_create_course.sql` (D4), all idempotent. Verify that they are embedded by checking `GetManifestResourceNames()` in a test. Commit: `feat(infrastructure): add course schema scripts`
- [x] 7.2 Implement `SqlScriptDatabaseInitializer` (ordered scripts, one transaction) and register it. Add integration tests on a temporary SQLite file: the tables exist, the seeds exist, and running twice causes no error. Verify that the tests pass. Commit: `feat(infrastructure): add database initializer`

## 8. Infrastructure Tasks — Chunk 8: Course repository

- [ ] 8.1 Implement `CourseRepository.ExistsByNormalizedNameAsync` and `AddAsync` (transaction, returns the id, translates `UNIQUE` violations into `DuplicateCourseException`) and register it. Add integration tests for insert/exists and for the duplicate `normalized_name`. Verify that the tests pass. Commit: `feat(infrastructure): persist courses`
- [ ] 8.2 Implement `GetHighestCodeSequenceAsync` with the D3 query. Add integration tests: no match gives `null`, only the base gives `1`, base plus `-2` gives `2`, and a different base with a similar prefix is ignored. Verify that the tests pass. Commit: `feat(infrastructure): query highest course code sequence`

## 9. Infrastructure Tasks — Chunk 9: Console

- [ ] 9.1 Implement `MainMenu` (1 Register course, 0 Exit), `CourseMenu` (input prompts, numeric re-prompt, catching `DomainException`) and `CourseView`, and register them. Update `Program.cs` to run the initializer and then the main menu. Verify manually with `dotnet run --project src/BasicSchoolSystem.ConsoleApp`: register "Ensino Médio" and see `EM<year>`, register "ENSINO MEDIO" and see the duplicate message, then exit. Commit: `feat(console): add course registration menu`
- [ ] 9.2 Update `ARCHITECTURE.md` (section 4.1 Key Schemas, plus the startup initializer) and the database section of `README.md`. Verify that the docs match the delivered scripts. Commit: `docs: document course schema and initializer`

## 10. Integration check

- [ ] 10.1 Run `dotnet test BasicSchoolSystem.slnx` and `openspec validate add-course-registration --strict`. Verify that both pass. Commit any fixes: `chore: final verification for course registration`

## Workflow follow-up

- After apply completes, the `verify-tests-and-mutation` lifecycle action runs automatically (tests plus Stryker.NET).
- Archive the change once review is satisfied.
