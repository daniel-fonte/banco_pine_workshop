# Implementation Guide

## Code Patterns

- Always follow the SOLID and DRY principles.
- Always depend on **contracts** instead of **concrete implementations**.
- Always give variables clear names.

## Restrictions

- Never install a library without the user's permission.
- Never implement sorting or grouping logic in code; always do it in database queries.

## Database

### Data Modeling

- Always follow the normalization rules.

### Queries

- Use transactions (commit/rollback) for critical queries.

## Git

- Use Gitflow as the main way to manage branches and commits.
- Create a separate branch for each feature, refactor, bugfix and hotfix, with a suffix based on the work type.
