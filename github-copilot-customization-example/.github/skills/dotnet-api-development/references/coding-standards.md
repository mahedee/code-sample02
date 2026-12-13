# Banking Application Coding Standards

Adapt these examples to the conventions already established in the repository.

## Naming
- Types, public members, and methods: `PascalCase`.
- Interfaces: `I` prefix, for example `ICustomerService`.
- Local variables and parameters: `camelCase`.
- Private fields: follow the repository convention (commonly `_camelCase`).

## API conventions
- Use resource-oriented, plural route names where appropriate, such as `/api/customers`.
- Use HTTP methods according to their semantics.
- Return consistent validation and error payloads.
- Do not expose internal exception messages to clients.
- Document request/response contracts and meaningful status codes.

## Database conventions
- Use EF Core migrations for schema changes.
- Review generated migrations before applying them.
- Use `AsNoTracking()` for read-only queries when appropriate.
- Avoid loading more columns or related records than needed.
- Consider indexes for frequently filtered or joined columns.

## Banking and customer-data safeguards
- Mask account numbers and other sensitive identifiers in logs and user-facing output.
- Do not include customer personal or financial data in test fixtures unless synthetic.
- Apply least-privilege authorization.
- Audit sensitive financial operations according to the application's existing audit design.
- Follow organizational data-retention and privacy requirements.
