# Multi-Platform Project Template

A comprehensive, reusable project template for building scalable applications across multiple platforms and programming languages. This template is designed for organizations to quickly scaffold new projects with standardized folder structure, build configurations, and best practices.

## Overview

This template provides a solid foundation for developing applications that span multiple technology stacks:

- **Backend (.NET)** — Layered architecture with Domain, Application, and API layers
- **Frontend (Node.js / React)** — Modern React with Vite, TypeScript, and best practices
- **Microservices (Python)** — Flask-based API starter for lightweight services

## Platform Structure

```text
.
├── src-net/                     # .NET backend
│   ├── api/                     # ASP.NET Core API and libraries
│   │   ├── Company.ProjectName/           # Domain layer (entities, models)
│   │   ├── Company.ProjectName.Application/   # Business logic layer
│   │   ├── Company.ProjectName.Api/           # HTTP API layer
│   │   ├── Company.ProjectName.Tests/         # Unit and integration tests
│   │   └── src-net.sln                        # Solution file
│   └── console/                 # .NET CLI projects (optional)
├── src-node/                    # Node.js projects
│   ├── react/                   # React UI application (Vite + TypeScript)
│   ├── api/                     # Node.js backend (optional)
│   └── console/                 # Node CLI tools (optional)
├── src-python/                  # Python projects
│   ├── api/                     # Flask/FastAPI backend starter
│   └── ui/                      # Python UI (Streamlit, etc.) (optional)
├── scripts/                     # Utility and deployment scripts
├── docs/                        # Documentation
├── .github/workflows/           # CI/CD workflows
└── README.md                    # This file
```

## Platform Selection Guide

Choose the platforms you need for your project:

| Platform | Use When | Starter | Quick Start |
|----------|----------|---------|------------|
| **.NET** | Building enterprise APIs, microservices, or applications requiring strong typing | ✅ Yes | `cd src-net/api && dotnet restore && dotnet build` |
| **Node.js (React)** | Building web frontends, single-page applications, or real-time dashboards | ✅ Yes | `cd src-node/react && npm install && npm run dev` |
| **Python** | Building lightweight APIs, data processing services, or scripting tools | ✅ Yes | `cd src-python/api && pip install -r requirements.txt && python app.py` |

**You can use any combination of these platforms.** Remove unused platform folders if they are not needed for your project.

## Prerequisites

### For All Projects

- Git
- Code editor (VS Code recommended)

### .NET Backend (src-net/api/)

| Tool | Minimum Version | Download |
|------|-----------------|----------|
| .NET SDK | 9.0 | [https://dotnet.microsoft.com/download](https://dotnet.microsoft.com/download) |
| Visual Studio Code (optional) | Latest | [https://code.visualstudio.com](https://code.visualstudio.com) |

### Node.js Frontend (src-node/react/)

| Tool | Minimum Version | Download |
|------|-----------------|----------|
| Node.js | 18 LTS | [https://nodejs.org](https://nodejs.org) |
| npm | 9+ | bundled with Node.js |

### Python Backend (src-python/api/)

| Tool | Minimum Version | Download |
|------|-----------------|----------|
| Python | 3.11+ | [https://www.python.org/downloads](https://www.python.org/downloads) |
| pip | 23+ | bundled with Python |

## Quick Start

### 1. Clone and Set Up

```bash
git clone <repository-url>
cd <project-name>
```

### 2. Backend (.NET) — Optional

```bash
cd src-net/api

# Restore NuGet packages
dotnet restore

# Build the solution
dotnet build

# Run the API
dotnet run --project Company.ProjectName.Api

# The API will be available at https://localhost:<port>
```

See [src-net/README.md](./src-net/README.md) for detailed backend setup.

### 3. Frontend (React) — Optional

```bash
cd src-node/react

# Install dependencies
npm install

# Start development server
npm run dev

# The app will open at http://localhost:5173
```

See [src-node/README.md](./src-node/README.md) for detailed frontend setup.

### 4. Python API — Optional

```bash
cd src-python/api

# Create virtual environment
python -m venv venv
source venv/bin/activate  # On Windows: venv\Scripts\activate

# Install dependencies
pip install -r requirements.txt

# Run the application
python app.py

# The API will be available at http://localhost:5000
```

See [src-python/README.md](./src-python/README.md) for detailed Python setup.

## Customization: Renaming from Template

This template uses `Company.ProjectName` as the generic placeholder. To customize your project:

### 1. Rename Everywhere

Replace all instances of:
- `Company.ProjectName` → your namespace (e.g., `Acme.OrderSystem`)
- `company-projectname` → your project slug (e.g., `acme-order-system`)

### 2. Key Files to Update

#### .NET (src-net/api/)
- `*.csproj` files — Project names and assembly names
- `Program.cs` — Namespace
- All source files — C# namespaces
- `src-net.sln` — Solution references (or rename the file)

#### React (src-node/react/)
- `package.json` — name, version
- `vite.config.ts` — Project name in comments
- `index.html` — Page title

#### Python (src-python/api/)
- `requirements.txt` — Optional: Update package names if forked
- `app.py` — Flask app name and configuration

### 3. Use a Script

You can use global find-and-replace in your editor:

- **VS Code:** `Ctrl+Shift+H` (Find and Replace) → Find `Company.ProjectName` → Replace all
- **Command Line:**
  ```bash
  find . -type f -name "*.cs" -o -name "*.csproj" -o -name "*.tsx" -o -name "*.json" | xargs sed -i 's/Company\.ProjectName/Acme.OrderSystem/g'
  ```

### 4. Run Validation

For .NET, check for placeholder markers:

```bash
cd src-net/api
dotnet build
```

The build system will warn if `Company.ProjectName` placeholders are detected.

## Architecture

### .NET Backend (Layered Architecture)

```
┌─────────────────────────────────────────────┐
│          HTTP API Layer                     │
│      (Company.ProjectName.Api)              │
│  • Minimal API endpoints                    │
│  • Request routing & validation             │
└──────────────┬──────────────────────────────┘
               │
┌──────────────▼──────────────────────────────┐
│      Business Logic Layer                   │
│  (Company.ProjectName.Application)          │
│  • Service interfaces                       │
│  • Business rules & orchestration           │
│  • CQRS handlers (optional)                 │
└──────────────┬──────────────────────────────┘
               │
┌──────────────▼──────────────────────────────┐
│        Domain Model Layer                   │
│      (Company.ProjectName)                  │
│  • Entities & value objects                 │
│  • Domain logic & rules                     │
│  • No framework dependencies                │
└─────────────────────────────────────────────┘
```

- **Domain:** Core business entities with audit trail support (`_BaseEntity`)
- **Application:** Business logic, services, and response wrappers
- **API:** HTTP endpoints and middleware

### React Frontend

```
src-node/react/
├── src/
│   ├── components/   # Reusable UI components
│   ├── pages/        # Page-level components
│   ├── utils/        # Helper functions and API clients
│   ├── App.tsx       # Root component
│   └── main.tsx      # Entry point
└── vite.config.ts    # Build and dev server config
```

### Python Backend

```
src-python/api/
├── app.py           # Flask application
├── requirements.txt # Python dependencies
└── .env.example     # Configuration template
```

## CI/CD

GitHub Actions workflows are configured in `.github/workflows/`:

- **Build & Test** — Runs on pull requests and merges to main
- **Linting** — Code style and quality checks
- **Deploy** — Automated deployment to staging/production (configure as needed)

See the workflow files for specific details and to customize for your needs.

## Documentation

- [src-net/README.md](./src-net/README.md) — Backend (.NET) setup and architecture
- [src-node/README.md](./src-node/README.md) — Frontend (Node/React) setup
- [src-python/README.md](./src-python/README.md) — Python API setup
- [scripts/README.md](./scripts/README.md) — Utility and deployment scripts
- [docs/TEMPLATE_USAGE.md](./docs/TEMPLATE_USAGE.md) — Template maintainer guide

## Development Workflow

1. **Create a branch** — `git checkout -b AAA/feature-name`
2. **Make changes** — Edit files across the relevant platform(s)
3. **Test locally** — Run build and test commands from each platform's directory
4. **Commit** — Keep backend and frontend changes in separate commits when possible
5. **Push and create PR** — GitHub Actions will run automated checks
6. **Merge** — After approval, merge to `main`

## Support & Contributing

- Report issues via GitHub Issues
- Submit pull requests for improvements
- See [CONTRIBUTING.md](./CONTRIBUTING.md) (if present) for contribution guidelines

## License

[Specify your license here, e.g., MIT, Apache 2.0, Proprietary]

---

**Ready to get started?** Pick the platforms you need and follow the Quick Start guide above. For detailed information, see the per-platform READMEs.
