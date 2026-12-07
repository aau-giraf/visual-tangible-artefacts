# Docker Setup

This project uses Docker Compose to run two PostgreSQL databases locally. Both databases are created automatically from SQL schema files the first time the containers start.

## Overview

| Service | Container name | Purpose | Schema file |
|---|---|---|---|
| `dbDummyCore` | `dummy_core_postgres_offline` | Offline dummy version of the Core database | `postgresql_dummy_core_schema.sql` |
| `dbVTA` | `vta-postgres` | The VTA database | `postgresql_schema.sql` |

Both services:

- use the `postgres:16` image
- run on the shared `vta-network` bridge network
- restart automatically unless manually stopped (`unless-stopped`)
- store their data in named Docker volumes, so data survives container restarts

`dbVTA` has `depends_on` with `condition: service_healthy` on `dbDummyCore`, so the VTA database only starts once the dummy Core database is healthy and accepting connections.

## Prerequisites

- [Docker Desktop](https://www.docker.com/products/docker-desktop/) installed and **running**
- A `.env` file in the repository root (see below)
- The two schema files in the repository root:
  - `postgresql_dummy_core_schema.sql`
  - `postgresql_schema.sql`

## Environment variables

Credentials and ports are read from the `.env` file in the repository root. The compose file expects these variables:

| Variable | Used by | Description |
|---|---|---|
| `POSTGRES_DUMMY_DB` | `dbDummyCore` | Database name |
| `POSTGRES_DUMMY_USER` | `dbDummyCore` | Database user |
| `POSTGRES_DUMMY_PASSWORD` | `dbDummyCore` | User password |
| `POSTGRES_DUMMY_PORT` | `dbDummyCore` | Host port mapped to container port 5432 |
| `POSTGRES_VTA_DB` | `dbVTA` | Database name |
| `POSTGRES_VTA_USER` | `dbVTA` | Database user |
| `POSTGRES_VTA_PASSWORD` | `dbVTA` | User password |
| `POSTGRES_VTA_PORT` | `dbVTA` | Host port mapped to container port 5432 |

Example `.env` (replace with your own values):

```env
# ==================== DATABASES ====================

# VTA Configuration
POSTGRES_VTA_DB=vta_dev
POSTGRES_VTA_USER=vta_user
POSTGRES_VTA_PASSWORD=vta_password
POSTGRES_VTA_PORT=5432

# Dummy Core Configuration
POSTGRES_DUMMY_DB=dummy_core_offline
POSTGRES_DUMMY_USER=dummy_core_user
POSTGRES_DUMMY_PASSWORD=dummy_core_password
POSTGRES_DUMMY_PORT=5433

# Connection Strings
# Format: Server=localhost;Port=${POSTGRES_VTA_PORT};Database=${POSTGRES_VTA_DB};User Id=${POSTGRES_VTA_USER};Password=${POSTGRES_VTA_PASSWORD}
# Built from the POSTGRES_* variables above, so they must be defined first.

ConnectionStrings__VTAConnectionString=Server=localhost;Port=${POSTGRES_VTA_PORT};Database=${POSTGRES_VTA_DB};User Id=${POSTGRES_VTA_USER};Password=${POSTGRES_VTA_PASSWORD}
ConnectionStrings__DummyCoreConnectionString=Server=localhost;Port=${POSTGRES_DUMMY_PORT};Database=${POSTGRES_DUMMY_DB};User Id=${POSTGRES_DUMMY_USER};Password=${POSTGRES_DUMMY_PASSWORD}


# ==================== BACKEND ====================

# Backend Configuration
ASPNETCORE_ENVIRONMENT=Development
ASPNETCORE_URLS=http://+:8080

# JWT Secret (CHANGE THIS IN PRODUCTION - minimum 32 characters)
JWT__SECRET=your-secret-key-change-this-in-production-minimum-32-characters-long


# ==================== TTS (Text-to-Speech) ====================

# AI API Configuration
# Base URL of the AI API that does the speech synthesis
AI_API_PORT=8100
AI_API_URL=http://localhost:${AI_API_PORT}/

# TTS Audio Storage
# Temporary folder for received .wav files (named by ttsId)
TTS_AUDIO_PATH=tmp/tts


# ==================== CORE API ====================

# Core API Configuration
# Base URL of the Core API that handles the main logic of the application
CORE_API_PORT=8080
CORE_API_URL=http://localhost:${CORE_API_PORT}/
```

## Starting the databases

Make sure Docker Desktop is running, then run this from the repository root:

```bash
docker compose up -d
```

The first start creates both databases from the SQL schema files and may take a little while.

To check that the containers are running:

```bash
docker compose ps
```

Both services should show as running, and `dbDummyCore` should show as `healthy`.

## Connecting to the databases

Look in the `.env` file for the credentials. With the default ports (`5432` and `5433`) the connection details are:

| | Dummy Core | VTA |
|---|---|---|
| Host | `localhost` | `localhost` |
| Port | `5432` | `5433` |
| Database | `POSTGRES_DUMMY_DB` | `POSTGRES_VTA_DB` |
| User | `POSTGRES_DUMMY_USER` | `POSTGRES_VTA_USER` |
| Password | `POSTGRES_DUMMY_PASSWORD` | `POSTGRES_VTA_PASSWORD` |

Example connection string for the VTA database:

```
Host=localhost;Port=5433;Database=<POSTGRES_VTA_DB>;Username=<POSTGRES_VTA_USER>;Password=<POSTGRES_VTA_PASSWORD>
```

Between containers on `vta-network`, use the service name as host (`dbDummyCore`, `dbVTA`) and the internal port `5432`.

You can also open a `psql` shell directly inside a container:

```bash
docker exec -it vta-postgres psql -U <POSTGRES_VTA_USER> -d <POSTGRES_VTA_DB>
```

## Common commands

| Command | What it does |
|---|---|
| `docker compose up -d` | Start the databases in the background |
| `docker compose ps` | Show status of the services |
| `docker compose logs -f dbVTA` | Follow the logs of a service |
| `docker compose stop` | Stop the containers (data is kept) |
| `docker compose down` | Stop and remove containers (data volumes are kept) |
| `docker compose down -v` | Stop and remove containers **and delete all data** |

## Changing the database schema

The SQL scripts in `/docker-entrypoint-initdb.d/` only run on the **first startup**, when the data volume is empty. If you change a schema file, reset the databases so the changes are applied:

```bash
docker compose down -v
docker compose up -d
```

> **Warning:** `down -v` deletes the volumes `dbVTA_data` and `dbDummyCore_data`, so all data in both databases is lost.

## Troubleshooting

### Port already in use

Make sure no other service on your machine uses the ports set in `.env` (`5432` and `5433`). Either stop the other service (e.g. a local PostgreSQL installation) or change the port in the `.env` file.

### Schema changes are not showing up

The init scripts only run on first startup. Run `docker compose down -v` followed by `docker compose up -d`.

### `dbVTA` does not start

`dbVTA` waits for `dbDummyCore` to become healthy. Check its status and logs:

```bash
docker compose ps
docker compose logs dbDummyCore
```

### Healthcheck keeps failing

The healthcheck for `dbDummyCore` currently has the user and database name hardcoded:

```yaml
test: ["CMD-SHELL", "pg_isready -U dummy_core_user -d dummy_core_offline"]
```

If the values of `POSTGRES_DUMMY_USER` or `POSTGRES_DUMMY_DB` in `.env` are different from `dummy_core_user` and `dummy_core_offline`, the healthcheck will fail and `dbVTA` will never start. Either use those exact values in `.env`, or change the healthcheck to use the variables:

```yaml
test: ["CMD-SHELL", "pg_isready -U ${POSTGRES_DUMMY_USER} -d ${POSTGRES_DUMMY_DB}"]
```

### Docker Desktop is not running

If you get an error like `Cannot connect to the Docker daemon`, start Docker Desktop and wait until it reports that it is running before trying again.

## Reference: `docker-compose.yml`

```yaml
services:

  dbDummyCore:
    image: postgres:16
    container_name: dummy_core_postgres_offline
    restart: unless-stopped
    environment:
      POSTGRES_DB: ${POSTGRES_DUMMY_DB}
      POSTGRES_USER: ${POSTGRES_DUMMY_USER}
      POSTGRES_PASSWORD: ${POSTGRES_DUMMY_PASSWORD}
    ports:
      - "${POSTGRES_DUMMY_PORT}:5432"
    volumes:
      - dbDummyCore_data:/var/lib/postgresql/data
      - ./postgresql_dummy_core_schema.sql:/docker-entrypoint-initdb.d/postgresql_dummy_core_schema.sql:ro
    networks:
      - vta-network
    healthcheck:
      test: ["CMD-SHELL", "pg_isready -U dummy_core_user -d dummy_core_offline"]
      interval: 10s
      timeout: 5s
      retries: 5

  dbVTA:
    image: postgres:16
    container_name: vta-postgres
    restart: unless-stopped
    environment:
      POSTGRES_DB: ${POSTGRES_VTA_DB}
      POSTGRES_USER: ${POSTGRES_VTA_USER}
      POSTGRES_PASSWORD: ${POSTGRES_VTA_PASSWORD}
    ports:
      - "${POSTGRES_VTA_PORT}:5432"
    volumes:
      - dbVTA_data:/var/lib/postgresql/data
      - ./postgresql_schema.sql:/docker-entrypoint-initdb.d/postgresql_schema.sql:ro
    networks:
      - vta-network
    depends_on:
      dbDummyCore:
        condition: service_healthy

networks:
  vta-network:
    driver: bridge

volumes:
  dbVTA_data:
    driver: local
  dbDummyCore_data:
    driver: local
```