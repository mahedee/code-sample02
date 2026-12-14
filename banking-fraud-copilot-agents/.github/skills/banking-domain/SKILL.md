---
name: banking-domain
description: Domain guidance for banking customer, account, fraud case, investigation, assignment, status transition, and audit concepts. Use when designing or implementing fraud case-management functionality.
---

# Banking Fraud Case Domain Skill

## Purpose
Provide consistent domain vocabulary and questions for a synthetic banking fraud case-management example. This is illustrative guidance, not a bank's approved business policy.

## Core concepts
- Customer: a person or organization known to the bank.
- Account: a financial account associated with a customer.
- FraudCase: an investigation record raised from a suspicious event or referral.
- CaseType: a classification such as suspicious transaction or account takeover.
- Priority: a triage classification such as low, medium, high, or critical.
- CaseStatus: the investigation lifecycle state.
- Investigator: an authorized staff member assigned to investigate.
- CaseAuditEvent: an immutable-style record of a significant case action, subject to the application's actual audit design.

## Questions to resolve before implementation
- Which case statuses and transitions are allowed?
- Who can create, view, assign, update, close, or reopen a case?
- Is access restricted by customer, business unit, geography, or role?
- What is the authoritative customer/account identifier?
- Which data fields are required, optional, masked, or prohibited?
- Which actions require audit events?
- Are duplicate case submissions possible, and is idempotency required?
- What are the retention and archival rules?

Do not invent answers. Ask the product/security owner or mark them as open decisions.

## Illustrative case fields
- CaseId
- CustomerId
- MaskedAccountReference (avoid storing a full account number unless explicitly required by the approved design)
- CaseType
- Description
- Priority
- Status
- AssignedInvestigatorId
- CreatedAtUtc
- UpdatedAtUtc
- Version/ConcurrencyToken where appropriate

## Domain invariants to consider
- A case must reference a valid customer according to the system's authoritative model.
- Only approved status transitions should be accepted.
- Assignment changes should be authorized and auditable.
- Closing or reopening a case may require additional business rules.
- A user must not access a case merely by guessing its identifier.

These are design prompts. Confirm the actual business rules before encoding them.
