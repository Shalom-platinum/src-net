# Template Usage Guide

This document is for engineers creating new repositories from this template.

## Creating a New Repository

1. In GitHub, click **Use this template** on this repository.
2. Set repository name using `kebab-case`.
3. Choose organization visibility and ownership rules.
4. Clone the new repository locally.

## What Should Stay in README

Keep `README.md` focused on project-specific content only:

- Brief project description
- Project summary and ownership
- Architecture overview
- Folder structure
- Quick start and local run/test commands

Do not keep template administration guidance in the generated project README.

## Required Rename Steps

1. Replace `Company.ProjectName` with your actual project name in:
   - Folder names
   - `.csproj` file names
   - Namespaces
   - Solution file references
2. Replace `ORG_NAME` and `REPO_NAME` placeholders in shared build properties.
3. Update project metadata in `README.md`.

## Naming Conventions

- Repository name: `kebab-case` (example: `customer-billing-api`)
- Solution and project names: `PascalCase` (example: `Company.CustomerBilling.Api`)
- Test projects: `<ProjectName>.Tests`
- Namespaces: match project names
- Branch names: `<type>/<ticket-or-scope>` (example: `feature/ab123-add-invoice-endpoint`)

## Required Validation Steps

Run from repository root:

```bash
dotnet restore
dotnet build
dotnet test
dotnet format --verify-no-changes
```

## CI and Automation

Baseline CI workflow is in `.github/workflows/ci.yml` and includes:

- Restore
- Build
- Test
- Formatting verification

Dependabot configuration is in `.github/dependabot.yml`.

## Package and Feed Standards

- Package versions are centralized in `Directory.Packages.props`.
- Internal package source is defined in `NuGet.config`.
- Never store feed credentials in source control.

Teams may extend CI with security scans, deployment jobs, or environment-specific checks.

## Governance

- Keep this template updated through pull requests.
- Review changes with platform/architecture owners.
- Publish notable template updates in repository release notes.
