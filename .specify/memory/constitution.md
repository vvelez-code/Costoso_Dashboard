<!--
Sync Impact Report
- Version change: template -> 1.0.0
- Modified principles:
	- Added five repository-specific principles for training delivery, abstraction,
		security, spec discipline, and incremental change
- Added sections:
	- Technical Standards and Constraints
	- Delivery Workflow and Quality Gates
- Removed sections:
	- None
- Templates requiring updates:
	- ✅ .specify/templates/plan-template.md
	- ✅ .specify/templates/spec-template.md
	- ✅ .specify/templates/tasks-template.md
- Follow-up TODOs:
	- None
-->

# ContosoDashboard Constitution

## Core Principles

### I. Training-First Offline Delivery
All features MUST run in a self-contained local training environment without
requiring live cloud dependencies. When production capabilities are referenced,
the training implementation MUST preserve the same user intent using local or
mocked substitutes so that the lab remains fully executable offline.

### II. Interface-Based Infrastructure Boundaries
Any infrastructure concern that may later move to Azure or another hosted
service MUST be accessed through explicit interfaces and dependency injection.
Business logic, UI flows, and data contracts MUST remain independent from the
current storage or integration provider so that local implementations can be
swapped without rewriting feature behavior.

### III. Role-Scoped Security and File Safety
Protected features MUST enforce authentication, role-based authorization, and
resource-level access checks at the page and service layers. File-handling
features MUST validate allowed types and size limits, avoid user-controlled
paths, store files outside web-accessible directories, and require authorized
download or preview flows.

### IV. Spec-Driven, Testable Outcomes
Every feature change MUST trace back to an approved specification, plan, and
task list. Requirements, acceptance scenarios, and success criteria MUST be
written in concrete, testable language so that MVP scope, manual validation,
and implementation decisions can be checked against documented business needs.

### V. Incremental, Reversible Change
Changes MUST be delivered in small, reviewable increments that preserve a
working application state. The implementation order MUST prioritize a usable
MVP, validate each slice before expanding scope, and prefer minimal designs
that satisfy current requirements over speculative abstractions.

## Technical Standards and Constraints

- The application stack MUST remain aligned with ASP.NET Core, Blazor Server,
	Entity Framework Core, and the existing layered structure unless a documented
	plan justifies an exception.
- Training implementations MUST continue using the mock authentication model
	while preserving a migration path to Microsoft Entra ID or equivalent.
- Data models SHOULD remain consistent with existing key and naming patterns so
	new entities integrate cleanly with current services and pages.
- Performance-sensitive features MUST include explicit targets when provided by
	stakeholder requirements and MUST avoid designs that block the UI or bypass
	server-side authorization.
- New document or file workflows MUST preserve auditability of user actions and
	support future cloud migration without schema-breaking rewrites.

## Delivery Workflow and Quality Gates

- Work MUST progress in this order: constitution, specification, clarification
	if needed, technical plan, tasks, implementation, and validation.
- Specifications MUST describe what users need and why; plans and tasks MUST
	describe how the solution will be implemented within this repository.
- MVP implementation MUST focus on independently testable user stories, with P1
	scenarios completed before lower-priority enhancements.
- Before accepting implementation changes, the team MUST verify that the build
	passes and that the relevant acceptance scenarios or focused manual checks are
	completed for the modified slice.
- Deviations from this constitution MUST be documented in the affected plan or
	task artifact with a clear reason and a simpler alternative considered.

## Governance

This constitution governs all specification, planning, task generation, and
implementation work for ContosoDashboard. Any amendment MUST update this file,
state the impact on downstream artifacts, and follow semantic versioning:
MAJOR for incompatible governance changes, MINOR for new principles or material
expansions, and PATCH for wording-only clarifications. Reviews MUST confirm that
new specs, plans, tasks, and code changes comply with these principles before
they are accepted.

**Version**: 1.0.0 | **Ratified**: 2026-06-22 | **Last Amended**: 2026-06-22
