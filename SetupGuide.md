# Setup guide for Backend

## Project Structure

```
visual-tangible-artefacts
├── .env                                  ← local secrets and connection strings (not committed)
├── .env.example                          ← template: copy to .env and fill in
├── .gitignore
├── docker-compose.yml                    ← starts the services (database)
├── postgresql_dummy_core_schema.sql      ← DB schema for the dummy core database
├── postgresql_schema.sql                 ← DB schema for the VTA database
├── README.Docker.md                      ← Docker-specific instructions
├── README.md
├── SetupGuide.md                         ← full setup walkthrough
├── VTA.sln                               ← solution file, open in Visual Studio / Rider
├── .github
│   └── workflows
│       └── dotnet-ci-cd.yml              ← CI/CD pipeline
├── Backend                               ← legacy backend
├── Backendv2                             ← this project
│   ├── appsettings.json                  ← app configuration
│   ├── Backendv2.csproj                  ← project file and NuGet dependencies
│   ├── Program.cs                        ← entry point, service and config setup
│   ├── src
│   │   ├── API                           ← Handlers, DTOs, routes
│   │   ├── DB.Data                       ← EF Core contexts, models, configurations
│   │   └── Tests
│   │       └── TestProject.csproj        ← test project
│   └── TestResults                       ← test output
├── Frontend                              ← Frontend written in Flutter and Dart
└── Resources
```


## Step 1: Requirements for the project to work

### .NET 10

Install .NET 10 for your platform:

- [Windows](https://learn.microsoft.com/en-us/dotnet/core/install/windows)
- [Linux](https://learn.microsoft.com/en-us/dotnet/core/install/linux)
- [macOS](https://learn.microsoft.com/en-us/dotnet/core/install/macos)

### Docker

Install [Docker Desktop](https://docs.docker.com/desktop/).


### Git

Install [Git](https://git-scm.com/install/).

### GitHub Desktop (optional)

Install [GitHub Desktop](https://docs.github.com/en/desktop/installing-and-authenticating-to-github-desktop/setting-up-github-desktop).


---


## Step 2: Clone the Repository

Make a clone of the repository to your computer, this can be done by following GitHub's guide: [Cloning a repository](https://docs.github.com/en/repositories/creating-and-managing-repositories/cloning-a-repository).

Repository: https://github.com/aau-giraf/visual-tangible-artefacts

This can also be done by using the console with the following command:
```bash
git clone https://github.com/aau-giraf/visual-tangible-artefacts.git
```

The currently supported backend is the `Backendv2` repository. The Backend folder is deprecated, Backendv2 is the updated backend. 
> **Tip:** When using the `dotnet` commands, make sure you are in the `Backendv2` directory. This can be done by running the command `cd Backendv2` in the console.


---


## Step 3: Create the configuration files

The project needs one config file that is not in the repository. Create it by copying the `.env.example` file to `.env` in the repository root. 
The `.env` file is made to contain secrets and connection strings that should not be committed to the repository.

| Copy this | To this | Location |
| --------- | ------- | -------- |
| `.env.example` | `.env` | Repository root (same place as `docker-compose.yml`) |


Keep the `.env` file in the repository root. Docker Compose looks for it beside `docker-compose.yml`, and the backend finds it by searching upward through the directory from `Backendv2/`.


The default values work for local development, so you don't need to edit anything.

> **Tip:** If the project is being deployed to a server, the `.env` file should be created on the server.\
> This means that all current values from the example files should be updated.\
> The `.env` file is not committed because it is in the `.gitignore` file.


## Step 4: Start the databases

Make sure that Docker Desktop is running, then run this from the repository root:

```bash
docker compose up -d
```

The first start using this command creates both databases from the SQL schema files and may take a little while to be created. To check that they are running use:

```bash
docker compose ps
```



> **Tip:** The SQL scripts that create the database only run on first startup, so if changes to the database script are made, remember to run the `docker compose down -v` command so the changes are reflected on the updated database.\
> Another thing to be sure of is that no other service on the machine is going to use the ports set in `.env` for the databases: `5432, 5433`. For a solution either stop your other service or change the port in the `.env` file.

> **Tip 2:** For credentials to connect with the databases, look in the `.env` file.

---

## Step 5: Run the backend

Go to the `Backendv2` folder and start the application:

```bash
cd Backendv2
dotnet run
```

The API listens on `http://localhost:8080`. Stop it with `Ctrl+C`.

> **Tip:** If it fails, check if another service uses the `8080` port and close it, or change the port used in `.env`.



## Step 6: Useful Commands to know
### .NET

| Command | Description |
| ------- | ----------- |
| `dotnet --version` | Shows the installed .NET version on the host machine |
| `dotnet run` | Runs the project from the current directory (e.g. `D:\...\visual-tangible-artefacts\Backendv2`) |
| `dotnet clean` | Removes all build outputs, resources and packages created at compile time |
| `dotnet restore` | Ensures all packages are retrieved for runtime |
| `dotnet build` | Compiles the project so it can be run |
| `dotnet test --project src/Tests/TestProject.csproj ` | Runs all tests for the project (the tests need the databases to run) |

### Docker

Start the containers defined in the project's `docker-compose.yml`:

```bash
docker compose up -d
```

Removes all of the project's containers and their saved volumes:

```bash
docker compose down -v
```

### Testing Endpoints

Endpoints can be tested from the command line or a page can be opened in the browser (you can only make GET requests in the browser). Replace `<insert a path here>` with the endpoint path.

#### PowerShell (Windows)

```powershell
Invoke-RestMethod -Method Post   "http://localhost:8080/<insert a path here>"
Invoke-RestMethod -Method Get    "http://localhost:8080/<insert a path here>"
Invoke-RestMethod -Method Put    "http://localhost:8080/<insert a path here>"
Invoke-RestMethod -Method Delete "http://localhost:8080/<insert a path here>"
```

#### curl (Linux / macOS)

```bash
curl -X POST   "http://localhost:8080/<insert a path here>"
curl -X GET    "http://localhost:8080/<insert a path here>"
curl -X PUT    "http://localhost:8080/<insert a path here>"
curl -X DELETE "http://localhost:8080/<insert a path here>"
```

