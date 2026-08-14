# Oncology Knowledge Agent

ASP.NET Core 8 + Angular 19 NG12-style oncology risk and chat assistant.

Integrations (free by default):
- **Azure AI** — local grounded oncology Q&A / risk narrative
- **Workday** — clinician directory lookup (mock)

```bash
dotnet run --project src/OncologyAgent.Api --urls http://127.0.0.1:5095
cd web && npm install && npm start -- --port 4208
```

## Authorship

Maintained by Finn6667.

## Testing

- **xUnit** — `dotnet test` (see `tests/`)
- **Jasmine + Karma** — `cd web && npm run test:ci`

Details: [TESTING.md](./TESTING.md)

## Docker

```bash
docker compose up --build
```

- API: `Dockerfile` (ASP.NET Core 8)
- Web: `Dockerfile.web` (Angular build + nginx)
