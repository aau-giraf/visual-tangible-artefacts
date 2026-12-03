# VTA Backend v2

Backend API for **VTA (Visual Tangible Artefacts)**, part of the GIRAF ecosystem. VTA is a communication tool built around boards of visual artefacts: each artefact is a card with an image, a label and an optional sound. This project is the REST API that stores and serves users, boards, artefacts and settings, and generates text-to-speech audio through the AI API.

## Tech Stack

| Area | Technology |
|------|------------|
| Framework | .NET 10 |
| API style | ASP.NET Core Minimal API (REST) |
| Request handling | Route files that delegate to handler classes |
| Database | PostgreSQL (Npgsql) |
| Data access | Entity Framework Core (`DbContext` + entity configurations) |
| Configuration | `.env` file loaded with DotNetEnv, plus `appsettings.json` |
| Testing | xUnit |

## Project Structure

```
backendv2/
├── Program.cs                 # App setup, DI registration, route mapping
├── appsettings.json           # Application configuration
├── Backendv2.csproj
├── endpoints.md               # Endpoint documentation
├── Properties/
│   └── launchSettings.json
├── tmp/tts/                   # Generated text-to-speech audio files (.wav)
└── src/
    ├── API/
    │   ├── Routes/            # Minimal API route mappings per feature
    │   ├── Controllers/       # Handlers containing the endpoint logic
    │   └── Dtos/              # Request/response objects
    │       └── UserDtos/      # Login, register, update, change password
    ├── DB.Data/
    │   ├── VtaContext.cs      # Main VTA database context
    │   ├── DummyCoreContext.cs# Stand-in for shared Core data
    │   ├── Models/            # Entity classes
    │   │   ├── VTAModels/
    │   │   └── DummyCoreModels/
    │   └── configurations/    # EF Core entity configurations
    │       ├── VTAConfigurations/
    │       └── DummyCoreConfigurations/
    └── Tests/                 # xUnit test project
        ├── API/
        └── DB.Data/
```

## Architecture

Endpoints are defined as **Minimal API route groups** in `Program.cs`. Each route delegates its work to a **handler**, which keeps routing separate from logic and makes the handlers easy to test.

```
HTTP request → Route group (src/API/Routes) → Handler (src/API/Controllers) → DbContext (src/DB.Data) → PostgreSQL
                                                     ↑
                                            DTOs (src/API/Dtos)
```

- **Routes**: map HTTP verbs and paths, one file per feature.
- **Handlers**: contain the logic for a feature (artefacts, auth, boards, users, user settings, TTS). Despite the folder name `Controllers`, the API uses Minimal API routing.
- **DTOs**: separate API request/response shapes from database entities.
- **Data layer**: `VtaContext` holds the VTA entities (artefacts, boards, artefact-board links, images, local images, local users, users, user settings). `DummyCoreContext` holds placeholder Core entities (citizens, non-citizens, classes, organizations, users, user roles, images).

### External services

| Service | How it is used |
|---------|----------------|
| **Core API** | Called through a named `HttpClient` (`CoreAPI`). The base address is currently `http://localhost:8080/` and must be updated for production. |
| **AI API** | The `TtsHandler` calls it for text-to-speech. Its base URL comes from `AI_API_URL`. |

## Database

Both databases are created from SQL schema files, and the EF Core contexts map onto the tables those files create. The project has no EF Core migrations, so the schema files are the source of truth for the database structure.

| Schema file | Database | EF Core context |
|-------------|----------|-----------------|
| `postgresql_dummy_core_schema.sql` | Dummy Core | `DummyCoreContext` |
| `postgresql_schema.sql` | VTA | `VtaContext` |

**Dummy Core** (`postgresql_dummy_core_schema.sql`) creates the tables `organization`, `class`, `user`, `citizen`, `nonCitizen`, `guardianship`, `userRole` and `image`, and inserts a small set of sample data.

**VTA** (`postgresql_schema.sql`) creates `local_user`, `local_image`, `userSettings`, `board`, `artefact` and `artefact-board`, and inserts sample data. It uses `postgres_fdw` to read `user` and `image` from the Dummy Core database as foreign tables, and `local_user` and `local_image` store the IDs copied from them.

Things to be aware of:

- Create the **Dummy Core database first**. The VTA schema reads from it when it inserts its initial data.
- The VTA schema defines the foreign server (host, port, database name) and the user mapping (username and password) near the top of the file. Adjust these to match your environment.
- The scripts error if the objects already exist, so run them on a fresh database.

Example (adjust database names, host and user):

```bash
psql -U <user> -d <dummy_core_db> -f postgresql_dummy_core_schema.sql
psql -U <user> -d <vta_db> -f postgresql_schema.sql
```

## Getting Started

## Testing

Tests are written with **xUnit** and live in `src/Tests`.

```bash
dotnet test src/Tests/TestProject.csproj
```

Current tests cover the TTS endpoint (`TestTts`, `HttpRequestTTSTest`) and the database context. `Placeholder.cs` files mark areas where tests are still to be added.

## Contributing

1. Create a feature branch from `dev-main-v2`
2. Make your changes and add or update tests
3. Run `dotnet test` and make sure everything passes
4. Open a pull request