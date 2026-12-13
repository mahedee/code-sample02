# GitHub Copilot customization example

This repository fragment demonstrates three complementary customization layers:

- `.github/copilot-instructions.md`: short rules that apply broadly to this repository.
- `.github/skills/dotnet-api-development/SKILL.md`: reusable domain-specific workflow and engineering knowledge.
- `.github/prompts/create-api.prompt.md`: a repeatable task that asks Copilot to create an API feature.

## Use in a project

1. Copy the `.github` directory into the root of your Git repository.
2. Review and tailor the instructions to your actual architecture, framework version, security requirements, and coding conventions.
3. Open the repository in a Copilot-enabled VS Code environment.
4. In Copilot Chat, select Agent mode.
5. Invoke `create-api` from the prompt picker (or type `/create-api` if prompt-file slash commands are available in your client).
6. Provide a concrete requirement, review the proposed changes, and approve tool actions deliberately.
7. Check the generated diff, run the build and tests, and verify security-sensitive behavior.

## Example request

Create a customer API with:
- CustomerId
- FirstName
- LastName
- Email
- PhoneNumber
- CreatedDate

Implement the CRUD operations using the architecture and patterns already present in this repository.

## Important notes

- This is a starter example, not a complete banking application or a guarantee of regulatory compliance.
- Replace illustrative banking safeguards with your organization's approved policies.
- Skills guide the agent; they do not enforce policy. Use CI checks, tests, linters, secret scanning, and security tooling for enforceable controls.
- Do not install third-party skills blindly. Inspect their instructions and any scripts before use.
- Prompt-file and skill discovery support can vary by Copilot client and version. Consult current GitHub documentation for the client you use.
