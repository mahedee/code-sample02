---
name: dotnet-api-development
description: Develop or modify .NET ASP.NET Core Web APIs using the repository's Clean Architecture, DTO, validation, dependency injection, EF Core, and error-handling conventions.
---

# .NET API Development Skill

## Before implementation
1. Inspect solution/project files and existing API patterns.
2. Confirm target framework and installed package versions.
3. Identify existing domain, application, infrastructure, API, and test boundaries.
4. Reuse existing patterns and abstractions.

## API design
- Use resource-oriented routes and appropriate HTTP methods.
- Use request/response DTOs; do not expose persistence entities.
- Validate all external input.
- Return consistent errors and appropriate status codes.
- Apply authentication and resource-level authorization as required.
- Use pagination for potentially large collections.
- Consider idempotency and concurrency where the business operation requires them.

## Implementation
- Keep business rules out of controllers.
- Use dependency injection.
- Use async I/O and propagate CancellationToken.
- Follow existing logging and exception middleware.
- Avoid leaking stack traces or sensitive values.
- Do not add packages without explaining the need.

## EF Core
- Follow existing DbContext/repository patterns.
- Use no-tracking queries for read-only paths when appropriate.
- Avoid N+1 queries and unnecessary eager loading.
- Review indexes and concurrency handling.
- Explain schema/migration impact before generating migrations.

## Completion
Build the affected projects, run relevant tests, inspect the diff, and report exact commands and outcomes. Do not claim verification that was not performed.
