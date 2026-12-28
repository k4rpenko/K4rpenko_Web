# K4rpenko Web

[![Live demo](https://img.shields.io/badge/live%20demo-k4rpenko.com-161b22?style=flat)](https://k4rpenko.com)
[![Last commit](https://img.shields.io/github/last-commit/k4rpenko/K4rpenko_Web?logo=github)](https://github.com/k4rpenko/K4rpenko_Web/commits/master)

![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-Web%20API-512BD4)
![Angular 22](https://img.shields.io/badge/Angular-22-DD0031?logo=angular&logoColor=white)
![TypeScript](https://img.shields.io/badge/TypeScript-6-3178C6?logo=typescript&logoColor=white)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-EF%20Core-4169E1?logo=postgresql&logoColor=white)
![Redis](https://img.shields.io/badge/Redis-cache-DC382D?logo=redis&logoColor=white)
![S3 RustFS](https://img.shields.io/badge/S3-RustFS-EA580C)
![Telegram Bot](https://img.shields.io/badge/Telegram-Bot%20CMS-26A5E4?logo=telegram&logoColor=white)
![Docker](https://img.shields.io/badge/Docker-compose-2496ED?logo=docker&logoColor=white)

Full-stack personal portfolio and project showcase platform powering [**k4rpenko.com**](https://k4rpenko.com). Built with an **ASP.NET Core 10** Clean Architecture backend, an **Angular 22** frontend, **S3/RustFS** media storage, and a dedicated **Telegram Bot** worker for managing posts and projects on the go.

## Architecture

```mermaid
flowchart LR
    User["Visitor / Admin"] --> Client["Angular 22 Client"]
    Client -->|HTTPS /api/*| API["ASP.NET Core 10 API<br/>Server :8080 / :8081"]
    Owner["Owner via Telegram"] --> Bot["Telegram Bot Service<br/>Server/TG"]

    API --> PG[("PostgreSQL<br/>DALPostgresSQL")]
    API --> Redis[("Redis<br/>DALRedis")]
    API --> S3[("S3 / RustFS<br/>DALS3")]

    Bot --> PG
    Bot --> S3
```

## Key Features

- **Portfolio & Blog Showcase** — serves curated projects (with detailed project views) and posts via the REST API.
- **Telegram Bot CMS (`Server/TG`)** — dedicated containerized .NET worker authenticated via owner allowlist (`TG__WhiteKey`) to publish and manage content and media directly from Telegram.
- **Clean Architecture Backend** — modular separation across domain models (`Core`), business logic (`Applications`), hashing (`Hash`), data access layers (`DALPostgresSQL`, `DALRedis`, `DALS3`), and tests (`Test`).
- **S3-Compatible Media Pipeline** — stores and serves uploaded assets through RustFS/S3 (`DALS3`).
- **Containerized Deployment** — multi-service Docker Compose stack (`Server/compose.yaml`) with HTTPS Kestrel certificate mounting.

## Project Structure

```text
K4rpenko_Web/
├── Client/                      # Angular 22 SPA (TypeScript 6, SCSS, Vitest)
│   └── src/app/
│       ├── pages/               # Public home & app views
│       ├── admin/               # Admin interface
│       ├── core/ & shared/      # Reusable UI components & services
│       └── models/ & SERVICE/   # API models & HTTP clients
└── Server/                      # .NET 10 solution (Server.slnx)
    ├── Server/                  # ASP.NET Core Web API (Controllers, FluentValidation, Swagger)
    ├── TG/                      # Containerized Telegram Bot worker
    ├── Core/                    # Domain models (Post, Project, S3Options) & service interfaces
    ├── Applications/            # Application use-cases & services
    ├── DALPostgresSQL/          # PostgreSQL persistence (EF Core / Npgsql)
    ├── DALRedis/                # Redis caching layer
    ├── DALS3/                   # S3 / RustFS object storage client
    ├── Hash/                    # Hashing utilities
    ├── Test/                    # Backend test suite
    └── compose.yaml             # Docker Compose setup (server + tg_bot)
```

## API Endpoints

| Method | Route | Description |
|---|---|---|
| `GET` | `/api/home/post` | Retrieve published posts |
| `GET` | `/api/home/project` | Retrieve portfolio projects |
| `GET` | `/api/home/project/{id}` | Retrieve detailed project by ID |

## Getting Started

### Backend (Docker Compose)

1. Create `Server/.env` with your environment variables:
   ```env
   HTTPS_CERT_PASSWORD=your-cert-password
   RUSTFS_SECRET_KEY=your-s3-secret
   TG_BOT_TOKEN=your-telegram-bot-token
   TG_USER_ID=your-telegram-user-id
   TG_DB_CONNECTION=Host=...;Database=...;Username=...;Password=...
   ```
2. Place your HTTPS certificate at `Server/server.pfx` and ensure the external Docker network `work` exists:
   ```bash
   docker network create work
   cd Server
   docker compose up --build
   ```

### Frontend (Angular 22)

```bash
cd Client
npm install
npm start
```

Run frontend unit tests with Vitest:

```bash
npm test
```
