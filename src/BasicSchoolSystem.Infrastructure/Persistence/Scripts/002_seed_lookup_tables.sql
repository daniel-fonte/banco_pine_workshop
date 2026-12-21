-- Seed data for the lookup tables. INSERT OR IGNORE keeps the script idempotent.
INSERT OR IGNORE INTO education_level (id, name) VALUES
    (1, 'Fundamental'),
    (2, 'Médio'),
    (3, 'Técnico'),
    (4, 'Superior');

INSERT OR IGNORE INTO period_type (id, name) VALUES
    (1, 'Year'),
    (2, 'Semester');
