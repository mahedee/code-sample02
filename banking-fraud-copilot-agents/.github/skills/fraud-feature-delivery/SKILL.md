---
name: fraud-feature-delivery
description: Coordinate a repeatable manual multi-agent workflow for a banking fraud-management feature: architecture planning, implementation, security review, and QA verification.
---

# Fraud Feature Delivery Workflow

Use this skill to guide a human-supervised workflow across the repository's custom agents.

## Stage 1 — Architect
Select the Solution Architect custom agent. Ask it to inspect the requirement and codebase and produce an implementation plan. It is read-only. Resolve open business and authorization questions before implementation.

## Stage 2 — Implement
Select the .NET Developer custom agent. Provide the approved plan and requirement. Ask it to implement only the agreed scope and report files changed, migration impact, build, and test results.

## Stage 3 — Security review
Select the Security Reviewer custom agent. Ask it to inspect the implementation and tests. It is read-only. Review each finding and decide whether it is valid and must be fixed.

## Stage 4 — QA
Select the QA Engineer custom agent. Ask it to add missing tests, run the relevant test suite, and report actual results. Do not treat a passing unit-test suite as proof of security or business correctness.

## Stage 5 — Human acceptance
The developer/technical lead reviews:
- The implementation diff.
- Architecture deviations.
- Security findings and remediation.
- Test results and gaps.
- Database migration and deployment impact.

Do not merge or deploy solely because an agent reports completion. Keep a human approval gate for production-impacting changes.
