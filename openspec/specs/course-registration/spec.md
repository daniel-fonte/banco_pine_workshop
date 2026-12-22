# course-registration Specification

## Purpose

Lets the school register its courses (long-running programs such as "Ensino Médio") with validated data and an automatically generated, unique course code.

## Requirements

### Requirement: Register a course
The system SHALL register a course from a name, an education level, a duration in periods, a period type (Year or Semester) and an optional description. A registered course SHALL be active and SHALL be returned with its generated code.

#### Scenario: Successful registration
- **GIVEN** no course named "Ensino Médio" exists and the current year is 2026
- **WHEN** the user registers "Ensino Médio", level "Médio", duration 3, period type Year
- **THEN** the course is stored as active with code `EM2026`
- **AND** the system shows the generated code to the user

#### Scenario: Description is optional
- **WHEN** the user registers a valid course without a description
- **THEN** the course is stored with no description

### Requirement: Course name validation
The course name SHALL be required, SHALL have leading and trailing spaces removed, and SHALL be at most 100 characters long after trimming.

#### Scenario: Empty name is rejected
- **WHEN** the user registers a course with an empty or whitespace-only name
- **THEN** the system rejects the registration with a message saying the name is required

#### Scenario: Name longer than 100 characters is rejected
- **WHEN** the user registers a course whose trimmed name has 101 characters
- **THEN** the system rejects the registration with a message about the maximum length

#### Scenario: Name is trimmed
- **WHEN** the user registers a course named "  Ensino Médio  "
- **THEN** the course is stored with the name "Ensino Médio"

### Requirement: Duration validation
The duration in periods SHALL be a whole number greater than zero.

#### Scenario: Zero or negative duration is rejected
- **WHEN** the user registers a course with duration 0 or less
- **THEN** the system rejects the registration with a message saying the duration must be greater than zero

### Requirement: Education level validation
The education level SHALL be one of the levels registered in the system: Fundamental, Médio, Técnico or Superior.

#### Scenario: Unknown education level is rejected
- **WHEN** the user registers a course with an education level that does not exist
- **THEN** the system rejects the registration with a message saying the education level is invalid

### Requirement: Code from multi-word names
When the course name has two or more relevant words, the base code SHALL be the first letter of each relevant word, uppercase and without accents, followed by the four-digit creation year.

#### Scenario: Initials of each relevant word
- **GIVEN** the current year is 2026
- **WHEN** the user registers "Análise e Desenvolvimento de Sistemas"
- **THEN** the base code is `ADS2026`

#### Scenario: Accents are removed
- **GIVEN** the current year is 2026
- **WHEN** the user registers "Técnico em Informática"
- **THEN** the base code is `TI2026`

### Requirement: Code from single-word names
When the course name has exactly one relevant word, the base code SHALL be the first three letters of that word, or all of its letters if it has fewer than three, uppercase and without accents, followed by the four-digit creation year.

#### Scenario: First three letters of a single word
- **GIVEN** the current year is 2026
- **WHEN** the user registers "Administração"
- **THEN** the base code is `ADM2026`

#### Scenario: Single word shorter than three letters
- **GIVEN** the current year is 2026
- **WHEN** the user registers "TI"
- **THEN** the base code is `TI2026`

### Requirement: Relevant words
A relevant word SHALL be a word that contains at least one letter and is not a connective. The connectives are, case- and accent-insensitive: a, o, as, os, e, de, da, do, das, dos, em, na, no, nas, nos, para, com. A name with no relevant word SHALL be rejected.

#### Scenario: Connectives are ignored regardless of case
- **GIVEN** the current year is 2026
- **WHEN** the user registers "Gestão DE Recursos Humanos"
- **THEN** the base code is `GRH2026`

#### Scenario: Name without relevant words is rejected
- **WHEN** the user registers a course named "de e 123"
- **THEN** the system rejects the registration with a message saying the name must contain at least one word

### Requirement: Creation year in the code
The year in the course code SHALL be the year of the date on which the course is registered.

#### Scenario: Year follows the registration date
- **GIVEN** the current date is 2027-01-02
- **WHEN** the user registers "Ensino Médio"
- **THEN** the base code is `EM2027`

### Requirement: Unique code with sequential suffix
Every course code SHALL be unique. When the base code is already used, the system SHALL append `-N`, where N is one more than the highest suffix already used with that base code, and 2 when only the base code itself is used.

#### Scenario: First collision
- **GIVEN** a course with code `EM2026` exists and the current year is 2026
- **WHEN** the user registers "Engenharia Mecânica"
- **THEN** the course is stored with code `EM2026-2`

#### Scenario: Further collisions
- **GIVEN** courses with codes `EM2026` and `EM2026-2` exist and the current year is 2026
- **WHEN** the user registers "Educação Musical"
- **THEN** the course is stored with code `EM2026-3`

### Requirement: Duplicate course prevention
The system SHALL reject a course whose name, compared ignoring case, accents and surrounding spaces, equals the name of an existing course.

#### Scenario: Same name with different accents and case
- **GIVEN** a course named "Ensino Médio" exists
- **WHEN** the user registers "ENSINO MEDIO"
- **THEN** the system rejects the registration with a message saying the course already exists
- **AND** no course is stored

### Requirement: Course registration from the console
The console application SHALL offer a main menu with a "Register course" option that asks for the course data, shows the generated code on success, and shows the validation message on failure without closing the application.

#### Scenario: Validation error keeps the application running
- **WHEN** the user enters invalid course data in the console
- **THEN** the system shows the validation message
- **AND** returns to the menu

#### Scenario: Exit from the main menu
- **WHEN** the user chooses the exit option in the main menu
- **THEN** the application ends
