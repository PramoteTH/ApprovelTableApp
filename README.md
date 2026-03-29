# ApproveAppForm

ระบบจัดการคำขออนุมัติ (Approval Transaction System) พัฒนาด้วย ASP.NET Core 10 + Vue 3 + PostgreSQL

## Tech Stack

| Layer | Technology |
|-------|-----------|
| Backend | ASP.NET Core 10 (.NET 10) |
| Frontend | Vue 3 + Vite + Axios |
| Database | PostgreSQL 16 |
| Migration | Liquibase |
| Web Server | Nginx (Alpine) |
| Container | Docker + Docker Compose |

## Project Structure

```
ApproveAppForm/
├── docker-compose.yml
├── backend/
│   ├── Controller/         # API endpoints
│   ├── BusinessFlow/       # Orchestration layer
│   ├── BusinessLogic/      # Validation logic
│   ├── Repository/         # Data access layer
│   ├── Models/             # Entity & request models
│   ├── Data/               # EF Core DbContext
│   ├── liquibase/          # Database migrations
│   │   ├── liquibase.properties
│   │   └── changelog/
│   │       ├── db.changelog-master.xml
│   │       └── changes/
│   │           ├── 001_create_approve_system_schema.xml
│   │           ├── 002_create_approve_status_table.xml
│   │           ├── 003_insert_approve_status_data.xml
│   │           ├── 004_create_approve_transaction_table.xml
│   │           └── 005_insert_approve_transaction_mock_data.xml
│   └── Dockerfile
└── frontend/
    ├── src/
    │   ├── views/
    │   ├── services/       # Axios API client
    │   └── router/
    ├── nginx.conf
    └── Dockerfile
```

## API Endpoints

| Method | Path | Description |
|--------|------|-------------|
| `GET` | `/api/approve/get-all-transaction-approve` | ดึงรายการคำขออนุมัติทั้งหมด |
| `POST` | `/api/approve/create-transaction-approve` | สร้างคำขออนุมัติใหม่ |
| `PATCH` | `/api/approve/update-transaction-approve` | อัปเดตสถานะคำขออนุมัติ |
| `GET` | `/api/health` | Health check |

## Database Schema

**Schema:** `approve_system`

```
approve_status
├── id      serial4 PK
└── name    varchar(50)

approve_transaction
├── id          serial4 PK
├── detail      varchar(50)
├── remark      text
├── status      int4 FK → approve_status(id)
├── created_at  timestamptz
└── updated_at  timestamptz
```

**Master data (approve_status):**

| id | name |
|----|------|
| 1 | รออนุมัติ |
| 2 | อนุมัติ |
| 3 | ไม่อนุมัติ |

## Getting Started

### Prerequisites

- [Docker Desktop](https://www.docker.com/products/docker-desktop/)

### Run with Docker Compose

```bash
docker compose up --build
```

ลำดับการ start ของ image:

```
postgres (healthy) → liquibase (migrate) → backend → frontend
```

| Service | URL |
|---------|-----|
| Frontend | http://localhost:5173 |
| Backend API | http://localhost:5207 |
| PostgreSQL | localhost:5432 |

### Stop

```bash
# หยุด services
docker compose down

# หยุดและลบ volume (ข้อมูล DB จะหายทั้งหมด)
docker compose down -v
```

## Local Development (without Docker)

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Node.js 22+](https://nodejs.org/)
- PostgreSQL 16

### Backend

```bash
cd backend
dotnet restore
dotnet run
# API จะรันที่ http://localhost:5207
```

### Frontend

```bash
cd frontend
npm install
npm run dev
# UI จะรันที่ http://localhost:5173
```

### Liquibase (local)

```bash
cd backend/liquibase
liquibase update
```

## Environment Variables

### Backend

| Variable | Default | Description |
|----------|---------|-------------|
| `ConnectionStrings__DefaultConnection` | `Host=localhost;Port=5432;Database=postgres;Username=postgres;Password=postgres` | PostgreSQL connection string |
| `ASPNETCORE_URLS` | `http://+:8080` | Port ที่ backend รับฟัง |
