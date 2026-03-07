# StudentAPI Frontend (React + Node.js Tooling)

A frontend starter for StudentAPI using React, TypeScript, and Vite (Node.js runtime/tooling).

## Tech Stack

- React 18 + TypeScript
- Vite (build/dev server)
- React Router
- Axios

## Project Structure

```text
src/
  app/
    layouts/            # Layout shells
    providers.tsx       # App-level providers (Auth, etc.)
    router.tsx          # Route definitions
  features/
    auth/
      pages/
      services/
    students/
      pages/
      services/
  shared/
    api/                # HTTP client
    components/         # Reusable UI/guards
    store/              # Global state (auth context)
    styles/             # Global CSS
    types/              # Shared TypeScript models
    utils/              # Helpers (storage, etc.)
  main.tsx
```

## Setup

1. Install dependencies:

```bash
npm install
```

2. Create env file from example:

```bash
cp .env.example .env
```

On Windows PowerShell:

```powershell
Copy-Item .env.example .env
```

3. Run development server:

```bash
npm run dev
```

## Environment Variables

- `VITE_API_BASE_URL`: API base for axios. Use `/api` in dev to go through Vite proxy.
- `VITE_API_PROXY_TARGET`: Proxy destination for `/api` (local BE or BE ngrok URL).
- `VITE_FE_NGROK_URL` / `VITE_FE_NGROK_HOST`: Frontend tunnel domain used for allowed hosts and HMR fallback.
- `VITE_BE_NGROK_URL`: Optional backend tunnel URL used as proxy fallback.

Example:

```env
VITE_API_BASE_URL=/api
VITE_API_PROXY_TARGET=http://127.0.0.1:5155
```

## Ngrok Setup (FE + BE)

Fast auto-setup from workspace root:

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\setup-ngrok.ps1
```

This script will:
- Start one ngrok agent session.
- Create two tunnels (`5155` for backend, `5173` for frontend).
- Auto-write tunnel URLs to `frontend/.env` and `studentAPI/.env` so FE proxy and BE CORS stay in sync.

1. Start backend locally on port `5155`.
2. Start frontend locally with `npm run dev`.
3. Open two tunnels:

```bash
ngrok http 5155
ngrok http 5173
```

4. Set env values:

```env
VITE_API_BASE_URL=/api
VITE_API_PROXY_TARGET=https://<your-be-ngrok>.ngrok-free.app
VITE_FE_NGROK_URL=https://<your-fe-ngrok>.ngrok-free.app
VITE_FE_NGROK_HOST=<your-fe-ngrok>.ngrok-free.app
```

5. Optional HMR hardening when websocket is unstable:

```env
VITE_HMR_HOST=<your-fe-ngrok>.ngrok-free.app
VITE_HMR_PROTOCOL=wss
VITE_HMR_CLIENT_PORT=443
```

## Architecture Notes

- `features/*` contains domain code and keeps API calls close to feature logic.
- `shared/*` contains cross-cutting concerns used by many features.
- Authentication token and user are persisted in local storage and attached via Axios interceptor.
- Routes are protected with role-aware guard component.
- Dashboard is role-aware (`ADMIN`, `LECTURER`, `STUDENT`) with customized home content.
- UI theme uses white surfaces with green/orange accents and responsive mobile layout.

## Implemented Modules

- `Dashboard`: role-aware cards and live API metrics.
- `Students`: list for `ADMIN`/`LECTURER`, full CRUD for `ADMIN`.
- `Lecturers`: list page for `ADMIN`.
- `Subjects`: list page for all authenticated roles.
- `Registrations`: list/create/delete for `ADMIN` and `STUDENT`.
- `Grades`: view for all roles, upsert for `ADMIN` and `LECTURER`.
- `Reports`: transcript query by MSSV for all roles.
- `System`: DB health + debug seed actions for `ADMIN`.
- `Account`: change password for all authenticated roles.

## Build

```bash
npm run build
npm run preview
```
