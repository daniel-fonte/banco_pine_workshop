-- Lookup tables referenced by course. Ids match the Domain enums EducationLevel and PeriodType.
CREATE TABLE IF NOT EXISTS education_level (
    id   INTEGER PRIMARY KEY,
    name TEXT    NOT NULL UNIQUE
);

CREATE TABLE IF NOT EXISTS period_type (
    id   INTEGER PRIMARY KEY,
    name TEXT    NOT NULL UNIQUE
);
