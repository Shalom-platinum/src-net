# src-node — Frontend (Node.js / React)

This folder contains all client-side applications built with **Node.js**, **TypeScript**, and **React**.

---

## Folder Structure

```
src-node/
├── react/                           # React SPA with Vite
│   ├── src/
│   │   ├── components/              # Reusable UI components
│   │   ├── pages/                   # Page-level components
│   │   ├── utils/                   # Helper functions, API clients
│   │   ├── App.tsx                  # Root component
│   │   ├── main.tsx                 # React entry point
│   │   ├── index.css                # Global styles
│   │   └── App.css                  # App-specific styles
│   ├── public/                      # Static assets
│   ├── package.json                 # Dependencies and scripts
│   ├── vite.config.ts               # Vite build configuration
│   ├── tsconfig.json                # TypeScript configuration
│   ├── tsconfig.node.json           # TypeScript for Node tools
│   └── index.html                   # HTML entry point
│
├── api/                             # Node.js backend (optional)
│   └── README.md
│
└── console/                         # Node CLI tools (optional)
    └── README.md
```

---

## Prerequisites

| Tool | Minimum Version | Download |
|------|-----------------|----------|
| Node.js | 18 LTS | [https://nodejs.org](https://nodejs.org) |
| npm | 9+ | bundled with Node.js |
| Code Editor | — | VS Code recommended |

Verify installation:

```bash
node --version
npm --version
```

---

## Getting Started

### 1. Install Dependencies

```bash
cd src-node/react

npm install
```

### 2. Start Development Server

```bash
npm run dev

# The app will open automatically at http://localhost:5173
```

### 3. Build for Production

```bash
npm run build

# Output goes to ./dist/
```

### 4. Preview Production Build

```bash
npm run preview
```

---

## Available Scripts

| Script | Purpose |
|--------|---------|
| `npm run dev` | Start development server with hot module replacement (HMR) |
| `npm run build` | Build optimized production bundle |
| `npm run preview` | Preview production build locally |
| `npm run lint` | Run ESLint to check code quality |
| `npm run type-check` | Run TypeScript compiler in check-only mode |

---

## Project Setup

### TypeScript Configuration

The project uses strict TypeScript settings for type safety:

- **Target:** ES2020
- **Strict Mode:** Enabled
- **Unused Variables:** Flagged as errors
- **Implicit Any:** Not allowed

### Vite Configuration

Vite is configured for:

- **Hot Module Replacement (HMR)** — Instant updates during development
- **Code Splitting** — Automatic chunk optimization
- **CSS Processing** — Built-in support for standard CSS
- **Source Maps** — Disabled in production for smaller bundle

---

## Folder Organization

### `src/components/`

Reusable UI components. Keep components small and focused:

```typescript
// src/components/Button/Button.tsx
interface ButtonProps {
  label: string;
  onClick?: () => void;
  variant?: 'primary' | 'secondary';
}

export function Button({ label, onClick, variant = 'primary' }: ButtonProps) {
  return <button className={`btn btn-${variant}`} onClick={onClick}>{label}</button>;
}
```

### `src/pages/`

Page-level components (full views mapped to routes):

```typescript
// src/pages/HomePage.tsx
export function HomePage() {
  return <div className="home-page">...</div>;
}
```

### `src/utils/`

Helper functions, API clients, and utilities:

```typescript
// src/utils/api.ts
export async function fetchFromApi<T>(endpoint: string): Promise<T> {
  const response = await fetch(`${API_BASE_URL}${endpoint}`);
  return response.json();
}
```

---

## API Integration

### Environment Variables

Create a `.env` file for API configuration:

```env
VITE_API_URL=http://localhost:5000
VITE_APP_NAME=Company ProjectName
```

Access in code:

```typescript
const apiUrl = import.meta.env.VITE_API_URL;
const appName = import.meta.env.VITE_APP_NAME;
```

### Fetching Data

Use the `api.ts` utility to communicate with the backend:

```typescript
import { fetchFromApi } from './utils/api';

// In a component
const data = await fetchFromApi<{ message: string }>('/api/example/hello');
```

---

## Styling

### Global Styles

Edit `src/index.css` for application-wide styles.

### Component Styles

Use CSS files or inline styles:

```typescript
import './Button.css';

export function Button() {
  return <button>Click me</button>;
}
```

Or with inline styles (not recommended for large projects):

```typescript
const buttonStyle = { padding: '10px', backgroundColor: '#007bff' };
export function Button() {
  return <button style={buttonStyle}>Click me</button>;
}
```

---

## Code Quality

### Linting

ESLint is configured to enforce code standards:

```bash
npm run lint
```

### Type Checking

Verify TypeScript correctness:

```bash
npm run type-check
```

---

## Deployment

### Static Hosting (Azure Static Web Apps, Vercel, Netlify, etc.)

1. **Build:**
   ```bash
   npm run build
   ```

2. **Deploy the `dist/` folder** to your hosting service.

### With Node.js Backend

If using `src-node/api/`:

1. Build the React app: `npm run build`
2. Serve `dist/` as static files from your Node backend
3. Configure API proxy in `vite.config.ts` if needed

---

## Troubleshooting

### Port 5173 Already in Use

```bash
npm run dev -- --port 3000
```

### Module Not Found Errors

```bash
npm install
```

### TypeScript Compilation Errors

```bash
npm run type-check
```

Review the error messages and ensure imports are correct.

### Hot Module Replacement Not Working

- Clear `.vite/` and `node_modules/`
- Restart the dev server

---

## Project Structure Example

After setting up your first feature:

```
src/
├── components/
│   ├── Button.tsx
│   ├── Navigation.tsx
│   └── Card.tsx
├── pages/
│   ├── HomePage.tsx
│   └── AboutPage.tsx
├── utils/
│   ├── api.ts
│   └── helpers.ts
├── App.tsx
├── App.css
├── main.tsx
└── index.css
```

---

## Next Steps

1. Explore the [main README](../README.md) for full project context
2. Build your first component in `src/components/`
3. Add pages to `src/pages/`
4. Connect to the backend API via `src/utils/api.ts`
5. Style your application in CSS files
6. Build and deploy to your hosting platform

---

## Resources

- [React Documentation](https://react.dev)
- [Vite Documentation](https://vitejs.dev)
- [TypeScript Handbook](https://www.typescriptlang.org/docs)
- [ESLint Rules](https://eslint.org/docs/rules/)

---

**Ready to build?** Run `npm run dev` and start coding! 🚀
