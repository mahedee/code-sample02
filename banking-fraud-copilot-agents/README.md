# Banking Fraud Management — GitHub Copilot Agents Starter

This package is a reusable VS Code / GitHub Copilot customization starter for a synthetic banking fraud case-management API.

## What's included

- `.github/copilot-instructions.md` — repository-wide engineering and data-safety rules.
- `.github/agents/*.agent.md` — four specialized agents:
  - Solution Architect (read/search)
  - .NET Developer (read/search/edit/execute)
  - Security Reviewer (read/search)
  - QA Engineer (read/search/edit/execute)
- `.github/skills/*/SKILL.md` — reusable domain, development, security, testing, and delivery workflows.
- `.github/prompts/*.prompt.md` — optional prompt-file examples for the legacy Local harness.

## Important prompt-file compatibility note

The current VS Code documentation says `.prompt.md` prompt files run in the legacy Local harness, which is deprecated and scheduled for removal in February 2027. They are included as examples, not as the primary workflow for the Copilot harness.

For the Copilot harness, use the custom agents and skills. Select an agent from the Agent picker, then provide the task in chat. Skills can be invoked with `/skill-name` or loaded automatically when their descriptions match the task. Check your installed VS Code/Copilot version and current documentation because capabilities evolve.

## Setup in VS Code

1. Open your existing repository in Visual Studio Code.
2. Copy this package's `.github` directory into the repository root. Merge carefully if `.github` already exists; do not overwrite existing workflows or configuration.
3. Ensure GitHub Copilot and GitHub Copilot Chat are installed and you are signed in.
4. Open the Chat view and select the Copilot harness/session target.
5. Run `Chat: Open Customizations` from the Command Palette (`Ctrl+Shift+P` on Windows).
6. Open the Agents tab and confirm the four workspace agents are listed. The agent files are in `.github/agents/`.
7. Open the Skills tab or type `/` in chat and confirm the skills are discoverable.
8. If an agent or skill is missing, check YAML frontmatter, exact folder/name matching, selected harness, workspace root, and the VS Code Agent Customizations editor.
9. Review the configured tools and actual tool activity. Tool availability depends on the installed client and extensions.

No special `chat.promptFiles` setting is required for the Copilot-harness agent/skill workflow described here.

## Suggested end-to-end workflow

### Example requirement

Build a Fraud Case API that can:
- Create a fraud investigation case.
- Retrieve a case by case ID.
- Retrieve cases for a customer.
- Assign an investigator.
- Change investigation status.
- Record an audit event for sensitive changes.

Use only synthetic sample data. The business owner must define allowed status transitions, roles, resource-access rules, and audit requirements.

### Stage 1 — Architecture

1. Select `Solution Architect` from the Agent picker.
2. Send:

   Analyze the Fraud Case API requirement in this repository. Inspect the existing architecture and produce an implementation plan. Do not edit files. Identify missing business and authorization decisions.

3. Review the plan and resolve open questions.

### Stage 2 — Implementation

1. Select `.NET Developer`.
2. Paste the approved plan and acceptance criteria.
3. Ask it to implement the agreed scope, add tests, and run the build/tests where practical.
4. Review every proposed change and migration.

### Stage 3 — Security review

1. Select `Security Reviewer`.
2. Ask:

   Perform a read-only security review of the Fraud Case API implementation. Focus on resource-level authorization, customer-data exposure, account masking, audit behavior, validation, and OWASP API risks.

3. Validate findings against the source code.

### Stage 4 — QA

1. Select `QA Engineer`.
2. Ask:

   Review the Fraud Case API tests, add missing scenarios for successful and denied access, invalid input, status transitions, and audit events. Run the relevant tests and report exact results.

3. Review failures and test coverage.

### Stage 5 — Human acceptance

Review the diff, test results, security findings, assumptions, migration impact, and deployment plan. Do not merge or deploy solely because an agent reports completion.

## Agent tool permissions

The agent files use Copilot built-in tool aliases:
- `read`
- `search`
- `edit`
- `execute`

The Architect and Security Reviewer are intentionally limited to `read` and `search`. Developer and QA have editing and execution tools because their tasks require them. Tool restrictions and approvals are not a substitute for human review or environment-level security controls.

## Team maintenance

- Keep project-specific agents and skills in source control.
- Review changes to agent instructions like code changes.
- Update skills when framework versions, architecture, or security policy changes.
- Test each agent with a small known scenario after modifying its instructions.
- Remove duplicated guidance; keep global rules in `copilot-instructions.md` and role-specific instructions in agent files.
- Inspect third-party skills before installing them; skills may include scripts and instructions.
- Never put secrets, production records, or sensitive customer data in prompts or examples.

## Limitations

These files are instructions for AI agents, not a guarantee of correct code, regulatory compliance, or security. Use automated CI checks, static analysis, secret scanning, tests, approvals, and security reviews for enforceable controls.
