# Project Instructions

- This project uses .NET 10 and ASP.NET Core Web API.
- Follow the existing Clean Architecture structure and conventions.
- Use Entity Framework Core for persistence.
- Use DTOs for API requests and responses; do not expose EF Core entities directly.
- Use dependency injection and asynchronous I/O APIs.
- Use cancellation tokens where appropriate.
- Validate external input and use centralized exception handling.
- Never hardcode credentials, tokens, or connection strings containing secrets.
- Do not log full account numbers or other sensitive customer information.
- Do not modify unrelated code.
- Run `dotnet build` and relevant tests after code changes.
- Explain build/test failures and any assumptions made.
