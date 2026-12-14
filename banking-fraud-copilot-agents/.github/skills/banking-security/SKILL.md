---
name: banking-security
description: Apply secure-design review guidance to banking APIs and fraud case workflows, especially authentication, authorization, customer-data protection, account masking, audit events, and OWASP API risks.
---

# Banking Application Security Skill

## Scope
Use this skill when designing, implementing, or reviewing features that handle customer, account, transaction, or fraud-investigation data. This is engineering guidance, not a compliance certification.

## Security checklist
- Authentication is required for protected operations.
- Authorization is checked for each operation and resource, not only at the route level.
- A caller cannot access another customer's case by changing an identifier.
- Input is validated server-side.
- Responses expose only fields required by the caller's role and purpose.
- Account identifiers and personal data are masked or minimized in logs.
- Secrets are stored in approved secret-management systems, not source code.
- Errors do not disclose stack traces, SQL, tokens, or sensitive values.
- Sensitive actions produce appropriate audit events.
- Rate limiting and abuse controls are considered for exposed endpoints.
- Tests cover both allowed and denied access.

## Review discipline
For every control, find evidence in code/configuration/tests. Mark it as:
- Confirmed in inspected code.
- Not found.
- Partially implemented.
- Cannot verify from the available repository.

Do not claim regulatory compliance or production security based on this checklist alone.
