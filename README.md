# <Project Name>

Brief description of what this project does and why it exists.

## Project Summary

- Purpose: <replace>
- Business Domain: <replace>
- Primary Owner Team: <replace>
- Technical Contacts: <replace>
- Runtime Environment: <replace>

## Architecture Overview

Describe the high-level architecture of the project.

- Application type: <replace>
- Main components: <replace>
- External dependencies: <replace>
- Data flow summary: <replace>

## Folder Structure

```text
.
|-- src-net/
|   |-- <ProjectName>/
|   `-- <ProjectName>.Api/
|-- tests/
|   `-- <ProjectName>.Tests/
|-- docs/
|-- Directory.Build.props
|-- Directory.Packages.props
`-- src-net.sln
```

## Quick Start

From the repository root:

```bash
dotnet restore src-net.sln
dotnet build src-net.sln --configuration Release --no-restore
dotnet test src-net.sln --configuration Release --no-build
```

## Getting Started Checklist

1. Rename solution, projects, folders, and namespaces to your actual project name.
2. Update this README with real project information.
3. Verify `NuGet.config` package sources for your environment.
4. Run the Quick Start commands and confirm CI passes.

## Additional Documentation

Template maintainer and developer usage instructions are in `docs/TEMPLATE_USAGE.md`.
