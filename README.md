# StajTakip

A full-stack internship management system for tracking interns and their assigned work items. The application provides a REST API backend and a lightweight web dashboard to manage intern records, assign tasks, and monitor task progress from a single screen.

## Features

- **Intern management** — Create, list, update, and delete intern records with unique email validation
- **Work item management** — Assign tasks to interns with title, description, and due date
- **Status tracking** — Update task status (`Pending`, `InProgress`, `Completed`, `Cancelled`)
- **Dashboard** — View summary statistics for interns and tasks
- **Filtering** — Filter work items by status from the web UI
- **API documentation** — Swagger UI available in Development mode
- **Database migrations** — Schema is applied automatically on API startup

## Tech Stack

| Layer      | Technology                                      |
| ---------- | ----------------------------------------------- |
| Backend    | ASP.NET Core 9, Entity Framework Core           |
| Database   | PostgreSQL 17                                   |
| Frontend   | HTML, CSS, Vanilla JavaScript                   |
| API Docs   | Swagger / OpenAPI                               |
| Deployment | Docker, Docker Compose                          |

## Project Structure

```
StajYonet/
├── StajTakip.Api/          # REST API (.NET 9)
│   ├── Controllers/        # API endpoints
│   ├── Data/               # EF Core DbContext
│   ├── DTOs/               # Request/response models
│   ├── Models/             # Domain entities
│   ├── Migrations/         # Database migrations
│   ├── compose.yaml        # Docker Compose setup
│   └── Dockerfile          # API container definition
└── StajTakip.Web/          # Web dashboard (static frontend)
    ├── index.html
    ├── app.js
    └── style.css
```

## Prerequisites

Choose one of the following setups:

**Option A — Docker (recommended)**

- [Docker](https://www.docker.com/) and Docker Compose

**Option B — Local development**

- [.NET 9 SDK](https://dotnet.microsoft.com/download)
- [PostgreSQL](https://www.postgresql.org/download/) (or run only the database via Docker)
- A static file server or browser for the frontend (e.g. VS Code Live Server)

## Getting Started

### Run with Docker

From the `StajTakip.Api` directory:

```bash
docker compose up --build
```

This starts:

| Service    | URL / Port                          |
| ---------- | ----------------------------------- |
| API        | `http://localhost:8080`             |
| Swagger UI | `http://localhost:8080/swagger`     |
| PostgreSQL | `localhost:5432`                    |

### Run locally

**1. Start PostgreSQL**

Ensure PostgreSQL is running and matches the connection string in `StajTakip.Api/appsettings.json`:

```json
"DefaultConnection": "Host=localhost;Port=5432;Database=stajtakipdb;Username=postgres;Password=postgres123"
```

Alternatively, start only the database container:

```bash
cd StajTakip.Api
docker compose up db -d
```

**2. Start the API**

```bash
cd StajTakip.Api
dotnet restore
dotnet run
```

The API runs at `http://localhost:5023` by default. Swagger is available at `http://localhost:5023/swagger`.

> **Note:** The web frontend is configured to call `http://localhost:8080/api`. When running the API locally on port `5023`, update `API_URL` in `StajTakip.Web/app.js` accordingly.

**3. Open the web dashboard**

Serve the `StajTakip.Web` folder with any static file server and open `index.html` in your browser.

Example with Python:

```bash
cd StajTakip.Web
python -m http.server 5500
```

Then visit `http://localhost:5500`.

## API Endpoints

### Interns

| Method   | Endpoint            | Description              |
| -------- | ------------------- | ------------------------ |
| `GET`    | `/api/interns`      | List all interns         |
| `GET`    | `/api/interns/{id}` | Get intern by ID         |
| `POST`   | `/api/interns`      | Create a new intern      |
| `PUT`    | `/api/interns/{id}` | Update an intern         |
| `DELETE` | `/api/interns/{id}` | Delete an intern         |

**Create intern example:**

```json
{
  "fullName": "Jane Doe",
  "email": "jane.doe@example.com",
  "department": "Software Engineering",
  "startDate": "2026-06-01T00:00:00Z"
}
```

### Work Items

| Method   | Endpoint                        | Description                          |
| -------- | ------------------------------- | ------------------------------------ |
| `GET`    | `/api/workitems`                | List work items (optional filters)   |
| `GET`    | `/api/workitems/{id}`           | Get work item by ID                  |
| `POST`   | `/api/workitems`                | Create a new work item               |
| `PUT`    | `/api/workitems/{id}`           | Update a work item                   |
| `PATCH`  | `/api/workitems/{id}/status`    | Update work item status only         |
| `DELETE` | `/api/workitems/{id}`           | Delete a work item                   |

**Query parameters for `GET /api/workitems`:**

- `status` — Filter by status (`Pending`, `InProgress`, `Completed`, `Cancelled`)
- `internId` — Filter by intern ID

**Create work item example:**

```json
{
  "title": "Prepare project documentation",
  "description": "Write setup and API usage docs",
  "dueDate": "2026-07-20T17:00:00Z",
  "internId": 1
}
```

**Update status example:**

```json
{
  "status": "InProgress"
}
```

## Data Model

### Intern

| Field        | Type     | Notes                    |
| ------------ | -------- | ------------------------ |
| `Id`         | int      | Primary key              |
| `FullName`   | string   | Max 100 characters       |
| `Email`      | string   | Unique, max 150 chars    |
| `Department` | string   | Max 100 characters       |
| `StartDate`  | DateTime | Defaults to UTC now      |

### Work Item

| Field         | Type             | Notes                         |
| ------------- | ---------------- | ----------------------------- |
| `Id`          | int              | Primary key                   |
| `Title`       | string           | Max 150 characters          |
| `Description` | string?          | Optional, max 1000 characters |
| `Status`      | WorkItemStatus   | See status values below       |
| `CreatedAt`   | DateTime         | Set on creation               |
| `DueDate`     | DateTime?        | Optional                      |
| `InternId`    | int              | Foreign key to Intern         |

**Work item statuses:** `Pending`, `InProgress`, `Completed`, `Cancelled`

Deleting an intern cascades and removes all associated work items.

## Configuration

| Setting            | Location                              | Default                                      |
| ------------------ | ------------------------------------- | -------------------------------------------- |
| Database connection| `StajTakip.Api/appsettings.json`      | `localhost:5432` / `stajtakipdb`             |
| API URL (frontend) | `StajTakip.Web/app.js`                | `http://localhost:8080/api`                  |
| Docker API port    | `StajTakip.Api/compose.yaml`          | `8080`                                       |
| Local API port     | `StajTakip.Api/Properties/launchSettings.json` | `5023`                          |

Environment-specific settings can be overridden in `appsettings.Development.json` or via environment variables (e.g. `ConnectionStrings__DefaultConnection` in Docker).

## Development

**Apply migrations manually (optional):**

```bash
cd StajTakip.Api
dotnet ef database update
```

Migrations run automatically when the API starts, so this step is only needed for manual database management.

**Build the API:**

```bash
cd StajTakip.Api
dotnet build
```

## License

This project is provided as-is for educational and internal use.
