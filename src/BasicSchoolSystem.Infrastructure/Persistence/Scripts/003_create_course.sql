-- Courses. normalized_name (uppercase, no accents, single spaces) enforces duplicate prevention.
CREATE TABLE IF NOT EXISTS course (
    id                  INTEGER PRIMARY KEY AUTOINCREMENT,
    code                TEXT    NOT NULL UNIQUE,
    name                TEXT    NOT NULL,
    normalized_name     TEXT    NOT NULL UNIQUE,
    education_level_id  INTEGER NOT NULL REFERENCES education_level (id),
    duration_in_periods INTEGER NOT NULL CHECK (duration_in_periods > 0),
    period_type_id      INTEGER NOT NULL REFERENCES period_type (id),
    description         TEXT    NULL,
    is_active           INTEGER NOT NULL DEFAULT 1,
    created_at          TEXT    NOT NULL
);
