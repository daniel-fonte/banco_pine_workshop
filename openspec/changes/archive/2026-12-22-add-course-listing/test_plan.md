# Test Plan

## Testing Approach

The testing strategy focuses on restoring stored courses in the Domain and on mapping them for display in the use case. Following `docs/TESTING-GUIDE.md`, the project uses unit tests only, and Infrastructure is never tested automatically.

- **Unit testing**: validates `Course.Restore`, `CourseCode.Restore`, `ListCoursesUseCase` and its registration in `AddApplication()`.
- **Manual functional check**: validates what unit tests cannot reach, which is the SQL query, its order, the row mapping and the console output.

| Requirement | Covered by |
| --- | --- |
| List all courses | Unit (every entity is mapped, active or not) and manual |
| Listed course data | Unit (restored values and mapping) and manual (labels) |
| Alphabetical order | Unit (repository order preserved) and manual (SQL order) |
| Empty listing | Unit (empty result) and manual (message) |
| Course listing from the console | Manual |

## Testing Resources

| Resource | Purpose | Required |
| --- | --- | --- |
| NUnit + NUnit3TestAdapter | Test framework and assertions | Yes (already installed) |
| Moq | Test doubles | Yes (already installed) |
| Microsoft.Extensions.DependencyInjection | Builds the provider in the registration test | Yes (already installed) |
| Stryker.NET | Mutation testing after apply | Yes (already installed) |
| Empty temporary folder | Working directory for the manual check, so that it uses a new database | Yes (manual check only) |

## Test Suites

| Test Suite | Component / Module | Responsibility |
| --- | --- | --- |
| `CourseCodeRestoreTests` (new) | `CourseCode.Restore` | Restoring a stored code and its base code |
| `CourseRestoreTests` (new) | `Course.Restore` | Restoring a stored course unchanged |
| `ListCoursesUseCaseTests` (new) | `ListCoursesUseCase.ExecuteAsync` | Mapping entities to list items |
| `DependencyInjectionTests` (existing) | `DependencyInjection.AddApplication` | Resolving the new use case |

Each new suite is tagged with `[Category("<Type>.<Method>")]`, using the names in the second column. `DependencyInjectionTests` keeps its current category.

## Test Cases

**CourseCodeRestoreTests**

- `Restore_StoredCode_KeepsValue`: Given a stored code, with or without a suffix, when it is restored, then `Value` equals the stored code.
- `Restore_StoredCode_ExtractsBaseCode`: Given a stored code, with or without a suffix, when it is restored, then `BaseCode` is the code without the suffix.
- `Restore_MissingValue_Throws`: Given a null, empty or whitespace-only value, when it is restored, then an `ArgumentException` is thrown.

**CourseRestoreTests**

- `Restore_StoredCourse_KeepsAllValues`: Given a full set of stored values, when the course is restored, then every property equals its stored value. The assertions are grouped, each with a message naming the property.
- `Restore_StoredStatus_IsKept`: Given an active or inactive stored course, when it is restored, then `IsActive` equals the stored status.
- `Restore_NoDescription_KeepsNull`: Given a stored course without a description, when it is restored, then `Description` is null.
- `Restore_NullCode_Throws`: Given a null code, when the course is restored, then an `ArgumentNullException` is thrown.
- `Restore_NullName_Throws`: Given a null name, when the course is restored, then an `ArgumentNullException` is thrown.

**ListCoursesUseCaseTests**

- `ExecuteAsync_StoredCourse_MapsToListItem`: Given the repository returns one course, when the use case runs, then the item has that course's code, name, level, duration, period type and status.
- `ExecuteAsync_InactiveCourse_IsListedAsInactive`: Given the repository returns an inactive course, when the use case runs, then the course is in the result with `IsActive` false.
- `ExecuteAsync_CoursesExist_KeepsRepositoryOrder`: Given the repository returns "Zootecnia" and then "Biologia", when the use case runs, then the items are in that same order. The input is deliberately not alphabetical, so sorting in code would fail the test.
- `ExecuteAsync_NoCourses_ReturnsEmptyList`: Given the repository returns no courses, when the use case runs, then it returns an empty list.
- `ExecuteAsync_CancellationToken_IsPassedToRepository`: Given a specific cancellation token, when the use case runs with it, then the repository is called once with that token.

**DependencyInjectionTests**

- `AddApplication_ResolvesListCoursesUseCase`: Given the Application services and the existing dummy `ICourseRepository`, when `IListCoursesUseCase` is resolved, then a `ListCoursesUseCase` is returned.

**Manual functional check**

Run from an empty temporary folder with `dotnet run --project <repository>/src/BasicSchoolSystem.ConsoleApp`:

1. Given a new database, when option 2 is chosen, then the "no courses" message appears and the main menu returns.
2. Given "Zootecnia", "Água e Solo" and "biologia" are registered in this order, when option 2 is chosen, then they appear as "Água e Solo", "biologia", "Zootecnia".
3. Given "Ensino Médio" is registered with level Médio, duration 3 and period type Year, when option 2 is chosen, then its row shows its generated code, "Ensino Médio", "Médio", `3 (Year)` and "Active".

The application cannot create an inactive course, so the "Inactive" label on the screen is checked by code review only.

## Test Doubles

| Test Double | Dependency / Component | Purpose | Usage |
| --- | --- | --- | --- |
| Stub (`Mock<ICourseRepository>`) | `ICourseRepository` | Provides fixed courses, built with `Course.Restore`, or an empty list | `ListCoursesUseCaseTests` |
| Mock (`Mock<ICourseRepository>`) | `ICourseRepository` | Verifies the call and its cancellation token | `ListCoursesUseCaseTests` |
| Dummy (`Mock.Of<ICourseRepository>()`) | `ICourseRepository` | Satisfies the container's build validation (already in place) | `DependencyInjectionTests` |

The Domain suites need no test doubles.

## Parameters

**CourseCodeRestoreTests**

| Parameter | Type | Test Values | Expected Result |
| --- | --- | --- | --- |
| `value` | `string` | `EM2026` | `Value` `EM2026`, `BaseCode` `EM2026` |
| `value` | `string` | `EM2026-2` | `Value` `EM2026-2`, `BaseCode` `EM2026` |
| `value` | `string` | `EM2026-10` | `Value` `EM2026-10`, `BaseCode` `EM2026` |
| `value` | `string` | `null`, `""`, `"   "` | `ArgumentException` |

**CourseRestoreTests**

| Parameter | Type | Test Values | Expected Result |
| --- | --- | --- | --- |
| `id` | `int` | 7 | Same value |
| `isActive` | `bool` | `true`, `false` | Same value |
| `description` | `string?` | Text, `null` | Same value |
| `createdAt` | `DateTimeOffset` | Fixed date with a `-03:00` offset | Same value and offset |
| `code`, `name` | `CourseCode`, `CourseName` | `null` | `ArgumentNullException` |

**ListCoursesUseCaseTests**

| Parameter | Type | Test Values | Expected Result |
| --- | --- | --- | --- |
| Repository result | `IReadOnlyList<Course>` | One active course | One item with the same data |
| Repository result | `IReadOnlyList<Course>` | One inactive course | One item with `IsActive` false |
| Repository result | `IReadOnlyList<Course>` | Two courses, not in alphabetical order | Two items, same order |
| Repository result | `IReadOnlyList<Course>` | Empty list | Empty list |
| `cancellationToken` | `CancellationToken` | Token from a `CancellationTokenSource` | Same token received by the repository |

**DependencyInjectionTests**

| Parameter | Type | Test Values | Expected Result |
| --- | --- | --- | --- |
| Requested service | `Type` | `IListCoursesUseCase` | Instance of `ListCoursesUseCase` |
