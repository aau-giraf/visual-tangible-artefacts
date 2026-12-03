# Setup guide for Backend

## Step 1: Clone the Repository

Clone the repository to your computer by following GitHub's guide: [Cloning a repository](https://docs.github.com/en/repositories/creating-and-managing-repositories/cloning-a-repository).

Repository: https://github.com/aau-giraf/visual-tangible-artefacts

```bash
git clone https://github.com/aau-giraf/visual-tangible-artefacts.git
```

The current backend is in the `Backendv2` folder inside the repository. The Backend folder is outdated, Backendv2 is the new and updated backend. 
> **Tip:** Run the `dotnet` commands from Backendv2.

---

## Step 2: Requirements for the project to work

### .NET 10

Install .NET 10 for your platform:

- [Windows](https://learn.microsoft.com/en-us/dotnet/core/install/windows)
- [Linux](https://learn.microsoft.com/en-us/dotnet/core/install/linux)
- [macOS](https://learn.microsoft.com/en-us/dotnet/core/install/macos)

### Docker

Install [Docker Desktop](https://docs.docker.com/desktop/).

### GitHub

Install [GitHub Desktop](https://docs.github.com/en/desktop/installing-and-authenticating-to-github-desktop/setting-up-github-desktop).

### Optional

Install [Git](https://git-scm.com/install/).

---


## Step 3: Create the configuration files

The project needs two config files that are not in the repository. Create each one by copying its `.example` file and renaming the copy.

| Copy this | To this | Location |
| --------- | ------- | -------- |
| `.env.example` | `.env` | Repository root (same as the `docker-compose.yml`) |
| `appsettings.json.example` | `appsettings.json` | `Backendv2/` folder |


Keep `.env` in the repository root. Docker Compose looks for it next to `docker-compose.yml`, and the backend finds it by searching upward from `Backendv2/`.


The default values work for local development, so you don't need to edit anything.


## Step 4: Start the databases

Make sure that Docker Desktop is running, then run this from the repository root:

```bash
docker compose up -d
```

The first start using this command creates both databases from the SQL schema files and may take a little while to be created. To check that they are running use:

```bash
docker compose ps
```

---

## Step 5: Run the backend

Go to the `Backendv2` folder and start the application:

```bash
cd .\Backendv2\
dotnet run
```

The API listens on `http://localhost:8080`. Stop it with `Ctrl+C`.



## Step 6: 
