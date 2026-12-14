---
name: review-security
agent: Security Reviewer
description: Perform a read-only security review of a banking API or feature.
argument-hint: Provide the API folder, files, or feature name.
---

Perform a read-only security review of:

${input:target:Specify the API folder, files, or feature to review}

Use banking-security and banking-domain skills. Inspect evidence in source, configuration, and tests. Report findings by severity with file/line, evidence, attack/failure scenario, impact, remediation, and suggested verification. Do not edit files, run commands, or claim dynamic testing.
