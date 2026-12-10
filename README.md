# Visual Tangible Artefacts

This repository is a monorepo containing both frontend and backend code for the VTA (Visual Tangible Artefacts) project. It is part of the GIRAF ecosystem.

**Contact:** For any questions or requests about the backend, contact Daniel Alberg Ibrahim (2026) at dibrah24@student.aau.dk

**Table of Contents**  
- [Quick Overview](#quick-overview)
- [Contributing to Visual Tangible Artefacts](#contributing-to-visual-tangible-artefacts)
  - [General Guidelines](#general-guidelines)
  - [Database-First Approach](#database-first-approach)
- [Naming Conventions](#naming-conventions)
  - [Dart (Frontend) Naming Conventions](#dart-frontend-naming-conventions)
  - [C# (API) Naming Conventions](#c-api-naming-conventions)
- [Standards & Architecture](#standards--architecture)
  - [REST API Design — Microsoft REST API Guidelines](#rest-api-design--microsoft-rest-api-guidelines)
  - [Flutter App Architecture — Official Flutter Architecture Guide](#flutter-app-architecture--official-flutter-architecture-guide)
 
## Flutter app configuration
The Flutter app reads its API and SyncService URLs from
`Frontend/vta_app/assets/cfg/app_settings.json`, which is gitignored. Create it once:

```bash
cd Frontend/vta_app
cp assets/cfg/app_settings.example.json assets/cfg/app_settings.json
```

**The app will not start without this file.** It throws at startup with a message naming
the fix. There are deliberately no built-in URL defaults: `assets/cfg/` was accidentally
dropped from `pubspec.yaml` in Feb 2026, and silent localhost fallbacks meant nobody
noticed the config had stopped loading.

Never commit `app_settings.json` - put shared secrets in the ignored file only.


## Questions and appsettings handover
For any questions or request for backend appsettings handover, contact rkrage22@student.aau.dk

## Important note:
  The backend targets .NET 10. Updating .NET versions has previously likely broken the package responsible for creating our swagger documentation, so check that Swagger still works after any framework or package upgrade.
  
## Quick Overview

- **Monorepo Structure:**  
  All frontend, backend, and tests reside in one repository.
  
- **Development Branches:**  
  - `dev-main`: Main integration branch. Features should be merged here first and tested.
  - `main`: Production branch. Code from `dev-main` is merged here after passing CI and review.

- **CI/CD Setup:**  
  - **CI** runs on GitHub-hosted runners for all pushes/PRs to `dev-main` or `main`.
  - **CD** runs on a self-hosted runner when changes are merged into `main`.
  - Workflows are defined in `.github/workflows/`.
  - Automated test runs use Docker and Testcontainers to create a clean MySQL environment for integration tests.

- **GitHub Projects & Issues:**  
  Task management uses GitHub Projects.  
  - Opening a new issue triggers a workflow that sets a start date.
  - Closing an issue triggers a workflow that sets an end date.
  - These workflows require a `GIT_TOKEN` secret in GitHub Actions.

- **Protected Branches & Reviews:**  
  - Direct pushes to `main` are blocked.
  - A PR from `dev-main` to `main` requires passing tests and at least one reviewer approval.
  - Admins can override in emergencies if needed.

- **Secrets and Configurations:**  
  - All example secrets and configurations are in the `.env.example`
  
- **Testing Environment:**  
  - Backend tests are written with xUnit and run automatically via `dotnet test` in CI.
  - Integration tests run against a clean PostgreSQL container created with Testcontainers.
  - EF migrations are auto-generated at test runtime, so no manual SQL scripts are needed.

## Backend Overview
 
The backend is a **.NET 10** API built with **Minimal APIs**. Endpoints are exposed as REST resources and the request logic lives in dedicated **handlers**, so endpoint definitions stay thin and map straight to a handler.
 
| Area | Technology |
|------|------------|
| Framework | .NET 10 (ASP.NET Core Minimal API) |
| API style | REST, with handlers per endpoint |
| Database | PostgreSQL via EF Core (Npgsql), database-first |
| Testing | xUnit, with Testcontainers for integration tests |


## Contributing to Visual Tangible Artefacts

### General Guidelines
Contributions typically follow a feature-branch-based workflow:
1. **Create an issue:** Start by opening an issue on GitHub to describe the feature, improvement, or bug fix.
2. **Branch off from `dev-main`:** Create a new branch named after the issue (e.g., `feature/issue-123-new-ui`).
3. **Implement and Test:** Develop your changes locally, add tests where applicable, and ensure all tests pass.
4. **Pull Request and Review:** Open a pull request (PR) from your feature branch into `dev-main`. If you’re uncertain about the correctness, request a code review.
5. **Merge to `main`:** After your code is tested and approved, it will be merged from `dev-main` into `main` for deployment.

**Tip:** Sometimes it helps to merge `dev-main` into your feature branch first to test against production-ready code, then finalize your changes and open a PR to merge into `main` (once the group agrees `dev-main` should enter `main`.)

**Branching Strategy Overview:**
  
![Branching strategy](https://github.com/aau-giraf/visual-tangible-artefacts/blob/dev-main/Resources/Branching.png)

### Database-First Approach
We follow a **DB-first approach**, meaning the database schema is the source of truth, and code models are generated from it.

**Workflow:**
1. **Design the database schema:** Define tables, relationships, and constraints in the database directly.
2. **Generate models from DB:**  
   Use `dotnet ef` scaffold commands to generate or update model classes:
   ```bash
   dotnet ef dbcontext scaffold "server=[server];port=[port];user=[user];password=[password];database=VTA" \
   Pomelo.EntityFrameworkCore.MySql -o scaffold -f
   ```
   This regenerates the entire DB context and model classes. For partial updates (only certain tables):
   ```bash
   dotnet ef dbcontext scaffold "server=[server];port=[port];user=[user];password=[password];database=VTA" \
   Pomelo.EntityFrameworkCore.MySql -o scaffold --table [Table1] --table [Table2] -f
   ```
3. **Auto-Generated DB Contexts:**  
   The DB context includes all tables. If concurrency or complexity is an issue, consider splitting your context into multiple smaller ones. Refer to existing contexts for examples.
4. **Regenerate after schema changes:**  
   Whenever the schema changes, regenerate the models to keep code and database aligned.

---

## Naming Conventions

### Dart (Frontend) Naming Conventions
- **Classes, Enums, Typedefs, Type Parameters:** `PascalCase` (UpperCamelCase)
  ```dart
  class SliderMenu { ... }
  typedef Predicate<T> = bool Function(T value);
  ```
- **Extensions:** `PascalCase` (UpperCamelCase)
  ```dart
  extension MyFancyList<T> on List<T> { ... }
  ```
- **Variables, Functions, Parameters, Named Constants:** `camelCase` (lowerCamelCase)
  ```dart
  var itemCount = 3;
  void alignItems(bool clearItems) { ... }
  ```
- **Directories and Files:** `lowercase_with_underscores`
  ```
  lib/
  my_widget.dart
  utils/
    string_helpers.dart
  ```
- **Import Prefixes:** `lowercase_with_underscores`
- **Acronyms:** Capitalize as words. For acronyms longer than two letters, `PascalCase`.
  ```dart
  class HttpRequest { ... }
  ```
- **Formatting:** Use `dart format` to format code.  
  Refer to [Dart style guidelines](https://dart.dev/effective-dart/style) for more details.
- **Documentation:** Document your code! Refer to [Dart documentation guidelines](https://dart.dev/effective-dart/documentation).

### C# (API) Naming Conventions
- **Classes, Enums, Structs:** `PascalCase`
  ```csharp
  class MyClass { ... }
  enum Colors { Red, Green, Blue }
  ```
- **Methods, Properties, Events:** `PascalCase`
  ```csharp
  public void FetchData() { ... }
  public string Name { get; set; }
  ```
- **Variables, Parameters:** `PamelCase`
  ```csharp
  int ItemCount = 3;
  void SetItemCount(int ItemCount) { ... }
  ```
- **Constants:** `PascalCase` with `const`
  ```csharp
  const int MaxItems = 10;
  ```
- **Interfaces:** Prefix with `I` + `PascalCase`
  ```csharp
  public interface IMyInterface { ... }
  ```
- **Namespaces:** `PascalCase`
  ```csharp
  namespace MyApplication.Data { ... }
  ```
- **Files:** One type per file, named after the type (`PascalCase`)
  ```
  MyClass.cs
  IMyInterface.cs
  Colors.cs
  ```
- **Acronyms:** Treat acronyms as words (`HttpRequest`, `IOHandler`)
- **Formatting:** Follow [C# Coding Conventions](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/coding-style/coding-conventions).
- **Documentation:** Use XML comments (`///`) and follow [Microsoft documentation guidelines](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/xmldoc/).

---

## Standards & Architecture

This project follows established industry standards for API design and client-side architecture. All contributors should be familiar with these references.

### REST API Design — Microsoft REST API Guidelines

**Reference:** [Microsoft Azure Architecture – API Design](https://learn.microsoft.com/en-us/azure/architecture/best-practices/api-design)

Key conventions applied in this project:

- **Flat resource-noun routes.** Endpoints use plural nouns representing the resource (`/api/Boards`, `/api/Artefacts`, `/api/Categories`, `/api/Sync`), not verb-based or namespace-nested paths. User identity comes from the JWT token, not the URL.
- **Standard HTTP verbs** map to CRUD:
  | Verb | Meaning |
  |------|---------|
  | `GET` | Retrieve resource(s) |
  | `POST` | Create a new resource |
  | `PUT` | Replace an entire resource |
  | `PATCH` | Partially update a resource |
  | `DELETE` | Remove a resource |
- **Consistent status codes:** 200 (OK), 201 (Created), 204 (No Content), 400 (Bad Request), 401 (Unauthorized), 403 (Forbidden), 404 (Not Found), 405 (Method Not Allowed), 500 (Server Error).

### Flutter App Architecture — Official Flutter Architecture Guide

**Reference:** [Flutter App Architecture](https://docs.flutter.dev/app-architecture)

The recommended pattern is **MVVM (Model-View-ViewModel)** with a **Repository/Service data layer**:

```
View (Widget) → ViewModel (ChangeNotifier) → Repository → Service/API
```

Current state of the Flutter app:
- **Views:** Widgets in `lib/src/ui/` render UI and listen to state.
- **ViewModels/Controllers:** Classes like `ArtifactBoardController`, `ArtefactController` act as ViewModels (extend `ChangeNotifier`, injected via `Provider`/`get_it`).
- **Services:** `BoardLayoutService`, `SyncService`, `SignalRService` handle specific API/protocol interactions.
- **Models:** `ArtefactModel`, `BoardModel` currently mix API calls with in-memory caching — these should ideally be split into pure data classes + repository layer per the Flutter guide.

> **Note:** The app does not yet have a formal Repository layer separating local DB from remote API. This is tracked as a planned improvement. See `docs/improvement_proposals.md` for details.

---

## Note

In the branch `deprecated-main` are the old backend if there could be a need for the old code