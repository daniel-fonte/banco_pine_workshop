# course-listing Specification

## Purpose

Lets the school view its registered courses, with their codes and main data, so that a course can be consulted after it is registered.

## Requirements

### Requirement: List all courses
The system SHALL list every registered course, regardless of its status, without asking the user for any filter.

#### Scenario: All registered courses are listed
- **GIVEN** the courses "Administração" and "Ensino Médio" are registered
- **WHEN** the user lists the courses
- **THEN** both courses are shown, each exactly once

#### Scenario: Newly registered course appears
- **GIVEN** the user has just registered "Ensino Médio"
- **WHEN** the user lists the courses
- **THEN** "Ensino Médio" is shown in the list

### Requirement: Listed course data
For each course, the listing SHALL show its code, name, education level, duration in periods with its period type, and status (Active or Inactive).

#### Scenario: Course data is shown
- **GIVEN** the active course "Ensino Médio" is registered with code `EM2026`, level Médio, duration 3 and period type Year
- **WHEN** the user lists the courses
- **THEN** its entry shows `EM2026`, "Ensino Médio", "Médio", the duration 3 with period type "Year", and "Active"

### Requirement: Alphabetical order
The listing SHALL be in ascending alphabetical order by course name, ignoring case and accents.

#### Scenario: Accents do not affect the order
- **GIVEN** the courses "Zootecnia", "Água e Solo" and "Biologia" are registered in this order
- **WHEN** the user lists the courses
- **THEN** they are shown in the order "Água e Solo", "Biologia", "Zootecnia"

#### Scenario: Case does not affect the order
- **GIVEN** the courses "biologia" and "Zootecnia" are registered
- **WHEN** the user lists the courses
- **THEN** "biologia" is shown before "Zootecnia"

### Requirement: Empty listing
When no course is registered, the system SHALL show a message saying that there are no registered courses.

#### Scenario: No courses registered
- **GIVEN** no course is registered
- **WHEN** the user lists the courses
- **THEN** the system shows a message saying that there are no registered courses

### Requirement: Course listing from the console
The console main menu SHALL offer a "List courses" option that shows the listing and then returns to the main menu.

#### Scenario: Return to the menu after listing
- **WHEN** the user chooses "List courses" in the main menu
- **THEN** the system shows the listing
- **AND** shows the main menu again
