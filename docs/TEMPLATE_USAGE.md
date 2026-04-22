# Template Usage Guide

This document is for engineers and template maintainers creating new repositories from this multi-platform template.

---

## Overview

This is a **multi-platform project template** supporting:

- **.NET Backend** (`src-net/api/`) — ASP.NET Core 9 with layered architecture
- **Node.js / React Frontend** (`src-node/react/`) — Vite + TypeScript + React
- **Python Services** (`src-python/api/`) — Flask starter

You can use any combination of these platforms. Remove unused platform folders if not needed.

---

## Creating a New Repository

### 1. Use This Template

In GitHub:

1. Click **Use this template** → **Create a new repository**
2. Set repository name in **kebab-case** (e.g., `acme-order-system`)
3. Choose organization, visibility, and description
4. Click **Create repository from template**

### 2. Clone and Set Up Locally

```bash
git clone <your-new-repo-url>
cd <your-repo-name>

# If using .NET backend
cd src-net/api && dotnet restore && cd ../..

# If using Node.js frontend
cd src-node/react && npm install && cd ../..

# If using Python backend
cd src-python/api && pip install -r requirements.txt && cd ../..
```

### 3. Remove Unused Platforms

If you don't need a platform, remove its folder:

```bash
# Remove Python if not using
rm -r src-python

# Remove Node.js if not using
rm -r src-node

# Remove .NET if not using
rm -r src-net
```

---

## Customization: From Template to Project

This template uses **`Company.ProjectName`** as the generic placeholder. Follow these steps to customize your project.

### Step 1: Choose Your Project Name

Examples:
- **Namespace:** `Acme.OrderSystem` (for .NET)
- **Slug:** `acme-order-system` (for folders, npm packages, Docker images)
- **Display Name:** `Acme Order System`

### Step 2: Global Find & Replace

Use your editor's find-and-replace feature to replace all occurrences:

#### Via VS Code

1. Open **Find and Replace** (`Ctrl+Shift+H` / `Cmd+Shift+H`)
2. Find: `Company.ProjectName`
3. Replace: `Acme.OrderSystem` (or your namespace)
4. Click **Replace All**
5. Find: `company-projectname`
6. Replace: `acme-order-system` (or your slug)
7. Click **Replace All**

#### Via Command Line (macOS/Linux)

```bash
find . -type f \( -name "*.cs" -o -name "*.csproj" -o -name "*.tsx" -o -name "*.json" -o -name "*.py" -o -name "*.md" \) -exec sed -i 's/Company\.ProjectName/Acme.OrderSystem/g' {} +
find . -type f \( -name "*.json" -o -name "*.yml" -o -name "*.md" \) -exec sed -i 's/company-projectname/acme-order-system/g' {} +
```

#### Via PowerShell (Windows)

```powershell
Get-ChildItem -Recurse -Filter "*.cs" | ForEach-Object {
    (Get-Content $_) -replace 'Company\.ProjectName', 'Acme.OrderSystem' | Set-Content $_
}

Get-ChildItem -Recurse -Filter "*.json" | ForEach-Object {
    (Get-Content $_) -replace 'company-projectname', 'acme-order-system' | Set-Content $_
}
```

### Step 3: Rename Files and Folders

#### .NET Backend

1. **Folder names:**
   - `src-net/api/Company.ProjectName/` → `src-net/api/Acme.OrderSystem/`
   - `src-net/api/Company.ProjectName.Application/` → `src-net/api/Acme.OrderSystem.Application/`
   - `src-net/api/Company.ProjectName.Api/` → `src-net/api/Acme.OrderSystem.Api/`
   - `src-net/api/Company.ProjectName.Tests/` → `src-net/api/Acme.OrderSystem.Tests/`

2. **File names:**
   - `Company.ProjectName.csproj` → `Acme.OrderSystem.csproj`
   - `Company.ProjectName.Application.csproj` → `Acme.OrderSystem.Application.csproj`
   - `Company.ProjectName.Api.csproj` → `Acme.OrderSystem.Api.csproj`
   - `Company.ProjectName.Tests.csproj` → `Acme.OrderSystem.Tests.csproj`

3. **Solution file (optional):**
   - `src-net/api/src-net.sln` → `src-net/api/acme-order-system.sln` (optional)

#### Node.js Frontend

1. **Update `package.json`:**
   ```json
   {
     "name": "acme-order-system-ui",
     "version": "1.0.0"
   }
   ```

#### Python Backend

1. **Update `src-python/api/.env.example`** (optional — for consistency)

### Step 4: Update Project Metadata

Edit `README.md` at the repository root:

1. Replace `<Project Name>` with your actual project name
2. Update the **Platform Structure** section with your actual folder organization
3. Update the **Architecture** section if different
4. Add your license information
5. Update any placeholder links or references

For platform-specific READMEs:
- `src-net/README.md` — Update if adding domain-specific patterns
- `src-node/README.md` — Update port numbers if different
- `src-python/README.md` — Update Flask app name if different

### Step 5: Update CI/CD Configuration

If using GitHub Actions:

1. Edit `.github/workflows/ci.yml` to match your project structure
2. Update any hardcoded paths or project names
3. Configure environment-specific variables
4. Set up deployment jobs (if needed)

---

## Validation Checklist

Run these commands from each platform root to ensure everything is set up correctly:

### .NET Backend

```bash
cd src-net/api

# Restore and build
dotnet restore
dotnet build

# Run tests
dotnet test

# Verify no placeholder strings remain
grep -r "Company\.ProjectName" . --include="*.cs" --include="*.csproj"
# ^ Should return nothing
```

### Node.js Frontend

```bash
cd src-node/react

# Install and build
npm install
npm run build

# Check for placeholder strings
grep -r "company-projectname" . --include="*.json" --include="*.ts" --include="*.tsx" --include="*.html"
# ^ Should return only package-lock.json (which auto-generated references are OK)
```

### Python Backend

```bash
cd src-python/api

# Create virtual environment and install
python -m venv venv
source venv/bin/activate  # or venv\Scripts\activate on Windows
pip install -r requirements.txt

# Run the app to test
python app.py

# Verify no placeholder strings remain
grep -r "Company\.ProjectName" . --include="*.py"
# ^ Should return nothing
```

---

## Naming Conventions

Adhere to these conventions across your project:

| Element | Convention | Example |
|---------|-----------|---------|
| **Repository Name** | kebab-case | `acme-order-system` |
| **.NET Namespace** | PascalCase, organization.project format | `Acme.OrderSystem.Api` |
| **.NET Project Folders** | Same as namespace | `Acme.OrderSystem.Api/` |
| **.NET File Names** | PascalCase, one public type per file | `UserService.cs` |
| **Base Classes** | Prefixed with `_` | `_BaseEntity` |
| **.csproj Files** | Match project namespace | `Acme.OrderSystem.csproj` |
| **npm Package Names** | kebab-case | `acme-order-system-ui` |
| **Python File Names** | snake_case | `user_service.py` |
| **Python Module Names** | lowercase | `user_module` |
| **Git Branches** | type/scope format | `feature/add-user-endpoint` or `bug/fix-auth-issue` |
| **Commit Messages** | Conventional Commits | `feat: add user authentication` |

---

## Build & Test Validation

Run these commands after renaming to ensure the template is properly configured:

### Full Build (from repository root)

```bash
# .NET
cd src-net/api && dotnet restore && dotnet build && dotnet test && cd ../..

# Node.js
cd src-node/react && npm install && npm run build && cd ../..

# Python
cd src-python/api && python -m venv venv && source venv/bin/activate && pip install -r requirements.txt && cd ../..
```

All commands should complete without errors.

---

## CI/CD Setup

### GitHub Actions

The template includes basic workflows in `.github/workflows/`:

1. **ci.yml** — Build and test on pull requests
   - Runs for changed platforms
   - Validates code quality
   - Runs unit tests

2. **dependabot.yml** — Automatic dependency updates
   - Creates PRs for outdated packages
   - Grouped by platform

### Customization

Customize workflows to add:
- Security scanning (SAST, dependency checks)
- Code coverage reporting
- Environment-specific deployments
- Docker builds and registry pushes

---

## Multi-Platform Development

### Running All Platforms Locally

1. **Terminal 1 — .NET Backend**
   ```bash
   cd src-net/api
   dotnet run --project Company.ProjectName.Api
   ```

2. **Terminal 2 — Python API (if used)**
   ```bash
   cd src-python/api
   python app.py
   ```

3. **Terminal 3 — React Frontend**
   ```bash
   cd src-node/react
   npm run dev
   ```

4. **Terminal 4 — Tests/CI**
   ```bash
   # Run tests as needed
   cd src-net/api && dotnet test
   ```

### API Coordination

Update your frontend API endpoint to point to the correct backend:

**React (.env):**
```env
VITE_API_URL=http://localhost:5000  # or :5273 for .NET
```

---

## Documentation Updates

After customization, update these files:

- **README.md** (root) — Project overview, platforms, quick start
- **src-net/README.md** — Backend setup and architecture
- **src-node/README.md** — Frontend setup and component structure
- **src-python/README.md** — Python API setup
- **docs/TEMPLATE_USAGE.md** — (This file) — Keeper for template maintainers only
- **.github/CONTRIBUTING.md** (optional) — How to contribute to this project

---

## Best Practices

### For Template Users

1. **Rename everything** before adding business logic
2. **Validate builds** after renaming to catch missed placeholders
3. **Keep platforms independent** — each should build and run on its own
4. **Update documentation** with project-specific information
5. **Configure CI/CD early** — before first commit to main

### For Template Maintainers

1. **Keep this guide updated** when template structure changes
2. **Test the rename flow** quarterly with a fresh clone
3. **Document breaking changes** in release notes
4. **Review all pull requests** against the template contract
5. **Update platform starters** when new versions are released (React, Flask, etc.)

---

## Troubleshooting

### "Project not found" when building .NET

**Issue:** `dotnet build` fails with project not found
**Solution:**
1. Ensure you're in `src-net/api/` directory
2. Verify `.csproj` files were renamed correctly
3. Check that `src-net.sln` references the correct project names

### React build fails after renaming

**Issue:** `npm run build` fails
**Solution:**
1. Ensure you ran `npm install` after file changes
2. Check `package.json` is valid JSON (no trailing commas)
3. Clear node_modules: `rm -r node_modules && npm install`

### Python import errors

**Issue:** `ModuleNotFoundError` when running Flask app
**Solution:**
1. Verify virtual environment is activated
2. Reinstall dependencies: `pip install -r requirements.txt`
3. Ensure `app.py` is in the correct directory

---

## Support

For questions or issues:

1. Consult the platform-specific READMEs in each `src-*/` folder
2. Check the main [README.md](../README.md) for context
3. Review the template repository's issues or discussions
4. Contact the template maintainers

---

**Ready to create a new project?** Follow the **Customization** steps above and you're good to go! 🚀

