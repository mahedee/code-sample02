---
name: create-api
description: Create a REST API feature in this repository using its existing architecture and development standards.
argument-hint: Describe the resource, fields, business rules, and required operations.
---

Implement the following API requirement:

${input:requirement:Describe the API requirement}

Use the `dotnet-api-development` skill and follow the repository's Copilot instructions.

## Workflow
1. Inspect the solution and identify existing patterns before editing.
2. Summarize a brief implementation plan.
3. Identify any ambiguous business rules or authorization requirements. Ask before making material assumptions.
4. Implement the feature in the appropriate existing layers.
5. Add or update request/response DTOs, validation, persistence, dependency registration, and API endpoints as required.
6. Add tests for success and relevant failure cases.
7. Review the diff for unrelated changes, sensitive-data exposure, and consistency.

## Constraints
- Reuse existing libraries and abstractions.
- Do not expose database entities directly.
- Do not hardcode secrets.
- Do not modify unrelated files.
- Do not create or apply a database migration without explaining its impact and obtaining confirmation where required.

## Completion report
List files created/modified, describe endpoints and status codes, state build/test commands and their actual results, and call out assumptions or outstanding work.
