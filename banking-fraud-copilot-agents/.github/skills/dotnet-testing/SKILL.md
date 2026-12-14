---
name: dotnet-testing
description: Design and run focused .NET unit and integration tests for API features, domain rules, authorization, audit behavior, validation, and regressions.
---

# .NET Testing Skill

## First inspect
- Identify the test framework and existing test project.
- Read nearby tests and follow their conventions.
- Find the documented build and test commands.
- Do not add new test packages without a reason.

## Test design
Cover:
- Normal successful behavior.
- Validation failures.
- Not-found and conflict cases.
- Business rule violations.
- Authorization denied and forbidden cases.
- Resource-level isolation between customers.
- Audit event creation.
- Sensitive-data masking.
- Dependency failure paths where meaningful.

## Test implementation
- Use synthetic data only.
- Prefer deterministic, independent tests.
- Assert observable behavior.
- Mock external systems at appropriate boundaries.
- Do not delete or weaken tests to hide defects.

## Execution and reporting
Run focused tests first, then broader tests when practical. Report exact commands, actual pass/fail counts, skipped tests, and environmental blockers. Never infer that tests passed from code inspection.
