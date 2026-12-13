---
name: dotnet-api-development
description: Develop or modify secure .NET 10 ASP.NET Core Web APIs using Clean Architecture, Entity Framework Core, validation, dependency injection, and automated tests. Use for API endpoints, application services, persistence changes, and related reviews.
---

# .NET API Development

## Purpose
Implement maintainable API features that fit the existing repository architecture and conventions.

## Before changing code
1. Inspect the solution, project files, existing endpoints, services, repositories, entities, DTOs, and tests.
2. Identify the established patterns. Prefer existing abstractions over introducing new ones.
3. Confirm the business requirement. Ask a concise question if a material requirement is ambiguous.
4. Propose a short implementation plan for changes spanning multiple layers.

## Architecture
Follow the architecture already used by the repository. If it uses Clean Architecture:
- Domain: entities and domain rules; avoid infrastructure dependencies.
- Application: use cases, DTOs, interfaces, and application-level validation.
- Infrastructure: EF Core, repository implementations, and external integrations.
- API: HTTP endpoints/controllers, middleware, and dependency registration.

Keep dependencies pointing inward. Do not add layers or abstractions without a concrete need.

## API and implementation standards
- Follow existing REST conventions and API versioning practices.
- Use request and response DTOs; never return EF Core entities directly.
- Use asynchronous I/O methods and pass CancellationToken through relevant call chains.
- Use dependency injection for services and infrastructure.
- Validate request data and return consistent error responses.
- Use appropriate HTTP status codes.
- Avoid leaking implementation details or sensitive data in responses.
- Keep methods focused and use clear names.

## Data access
- Follow the project's existing EF Core and repository patterns.
- Use `AsNoTracking()` for read-only queries where appropriate.
- Avoid N+1 queries and unnecessary eager loading.
- Consider indexes and query performance for frequently queried fields.
- Do not create or apply a database migration without explaining its schema impact.
- Never place credentials or secrets in source control.

## Security
- Apply authentication and authorization according to the existing application design.
- Enforce least privilege and resource-level authorization where needed.
- Validate and normalize untrusted input.
- Avoid logging secrets, access tokens, full account numbers, or unnecessary personal data.
- Do not invent security guarantees. Flag unresolved security assumptions.

## Testing
- Follow the test framework and conventions already in the repository.
- Use xUnit if the project uses xUnit; do not introduce a new framework unnecessarily.
- Cover successful, validation-failure, not-found, unauthorized/forbidden, and relevant error paths.
- Mock external dependencies at appropriate boundaries.
- Prefer meaningful behavior assertions over implementation-detail assertions.

## Completion checklist
1. Build the affected solution/projects.
2. Run relevant unit and integration tests when available.
3. Report commands executed and actual results.
4. List created and modified files.
5. Identify assumptions, migration implications, and remaining risks.
6. Do not claim tests passed unless they were actually run.
