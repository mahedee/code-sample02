# Banking Fraud Management — Copilot Instructions

## Technology
- Target .NET 10 and ASP.NET Core Web API unless the repository shows a different target.
- Use the repository's existing Clean Architecture conventions.
- Use Entity Framework Core and the configured relational database provider.
- Follow the existing test framework; prefer xUnit and Moq only when already used.

## Architecture
- Domain: entities, value objects, and business rules.
- Application: use cases, DTOs, interfaces, and application validation.
- Infrastructure: persistence and external integrations.
- API: HTTP endpoints, middleware, authentication/authorization configuration.
- Keep dependencies pointing inward. Do not add layers without a concrete reason.

## Engineering
- Inspect the repository before proposing or changing code.
- Reuse existing abstractions, packages, naming, and error-handling conventions.
- Use asynchronous I/O and pass CancellationToken through relevant call chains.
- Do not expose EF Core entities directly from API endpoints.
- Do not modify unrelated files.
- Do not claim a build or test passed unless it was actually run and passed.

## Banking data protection
- Use synthetic data in examples and tests.
- Never log secrets, access tokens, full account numbers, or unnecessary personal data.
- Mask account identifiers in logs and user-facing output where appropriate.
- Enforce authentication, authorization, and resource-level access checks.
- Preserve audit history for sensitive case-management operations.
- Do not assume a compliance requirement that is not documented by the project owner.

## Safe execution
- Never connect to production systems or use production customer data.
- Explain database migration impact before creating a migration.
- Do not apply migrations to shared or production databases.
- Ask before destructive operations, external side effects, or changes to shared environments.
