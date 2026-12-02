<p align="right">🇬🇧 English · <a href="README.tr.md">🇹🇷 Türkçe</a></p>

# ArchiArk

A full-stack .NET 9 web application with a **layered architecture**, built for an architecture office: a public corporate site (projects, services, news, team, contact) and a role/permission-based **admin panel**.

🌐 **Live demo:** <https://archiark.fatihaltuntas.com>

> **Note:** This is a practice project. I built it by following Erhan Gündüz's Udemy course [.NET 9 API & MVC N-Layered Best Practices Architecture](https://www.udemy.com/course/net-9-api-mvc-n-layered-best-practices-mimari-gelistirme/) (in Turkish). I applied the course's architectural backbone (layers, repository/Unit of Work, Result Pattern, validation, authentication, etc.), but used **my own HTML template** instead of the course's, and added many features **beyond the course scope**. Which part comes from where is listed [below](#course-and-scope).

### 🎬 Demo video (60 s)

A guided tour of the live site and the admin panel. Click the image to play the video.

[![ArchiArk tour](assets/demo/tour.jpg)](assets/demo/tour.mp4)

<sub>Music: Sascha Ende, [ende.app](https://ende.app/en) (CC BY 4.0)</sub>

---

## Table of contents

- [Course and scope](#course-and-scope)
- [Highlights](#highlights)
- [Architecture](#architecture)
- [Tech stack](#tech-stack)
- [Best practices applied](#best-practices-applied)
- [Deep dive](#deep-dive)
- [Running locally](#running-locally)
- [Deployment (CI/CD)](#deployment-cicd)
- [Known gaps](#known-gaps)

---

## Course and scope

The course teaches separating the EF Core data layer from business logic, building a "best practices" N-Tier architecture with API and MVC in .NET, and designing for modularity and scalability. I split what the project uses by origin:

**📘 Followed from the course**
- Layered (N-Tier) solution: Entity → DataAccess → Business → API, plus a separate MVC UI
- Generic repository and Unit of Work, soft delete and audit interceptor
- Result Pattern, DTO separation, FluentValidation, Mapster, automatic DI registration with Scrutor
- ASP.NET Core Identity, JWT and cookie authentication, role management, admin panel login
- API controllers and an MVC admin panel (CRUD for 14 entities), image upload (S3)
- Splitting public pages into **ViewComponents**

**⭐ Not in the course, added by me**
- **Public site:** home, about, services, projects, news, contact on my own HTML template; filtering, pagination, SEO-friendly URLs
- **Fine-grained permission system:** role × permission matrix editable from the panel, permissions derived from controller name + HTTP method, read-only Demo role
- **Visitor accounts:** separate Admin/Site cookie schemes, only logged-in visitors can comment, admin replies, unread message/comment counters
- **Resilience:** the site stays up when the API is down, with per-section fallback views, timeouts and fail-fast
- **SEO:** meta/Open Graph/canonical tags, sitemap, robots
- **Going live:** Docker images, automatic deployment with GitHub Actions (restricted SSH key), reverse proxy (Caddy), automatic database backups
- Account lockout, Turkish Identity error messages, profile/password change

In the tables and sections below this split is also marked with **Course** / **Extra** labels.

---

## Highlights

**Public site**
- Home, about, services (+ detail), projects (+ detail, related projects), news (+ detail, comments), contact form
- Filtering by category, tag and search; pagination
- Visitor registration/login; only logged-in visitors can comment
- SEO: per-page title/description, canonical, Open Graph/Twitter tags, `sitemap.xml`, `robots.txt`
- Even when the API is slow or down the site does not crash; affected sections hide themselves (see [Resilience](#resilience-the-site-survives-an-api-outage))

**Admin panel**
- Full CRUD for 14 entities: about us, banner, service, project, news, category, tag, team, testimonial, contact info, social link, message, comment, etc.
- **Role-based permission matrix, editable from the panel** (module × View/Create/Edit/Delete)
- Unread message/comment counters, admin replies to comments, image upload (S3), rich text editor
- Read-only **Demo** role so visitors can safely explore the panel

### Try the admin panel

You can sign in to the panel with the read-only **Demo** account. It can only view: it cannot see users, roles, comments or messages, cannot change any record and cannot change its own password.

| | |
|---|---|
| Panel | <https://archiark.fatihaltuntas.com/Admin> |
| Email | `<DEMO_EMAIL>` |
| Password | `<DEMO_PASSWORD>` |

---

## Architecture

Dependencies always flow **inward**. `WebUI` references no layer directly; it consumes the API over HTTP only.

```mermaid
flowchart LR
    subgraph Solution
        API[ArchiArk.API] --> Business[ArchiArk.Business]
        Business --> DataAccess[ArchiArk.DataAccess]
        DataAccess --> Entity[ArchiArk.Entity]
    end
    WebUI[ArchiArk.WebUI<br/>MVC] -. HTTP / JWT .-> API
```

| Layer | Responsibility |
|---|---|
| **Entity** | Plain entity classes, shared `BaseEntity` (`Id`, `CreatedAt`, `UpdatedAt`, `IsDeleted`), enums, Identity user/role |
| **DataAccess** | EF Core `DbContext`, generic repository, Unit of Work, soft-delete/audit interceptor, DI registration |
| **Business** | DTOs, services, FluentValidation validators, Mapster mappings, `BaseResult<T>`, JWT and permission generation |
| **API** | Thin controllers, JWT validation, authorization filters, OpenAPI/Scalar |
| **WebUI** | Admin panel (Area) + public site, talks to the API through typed `HttpClient`s, cookie authentication |

### Production topology

```mermaid
flowchart LR
    Browser((Browser)) -->|HTTPS| Caddy[Caddy<br/>reverse proxy + automatic TLS]
    Caddy --> Web[archiark-web<br/>WebUI]
    Web -->|internal network, JWT| Api[archiark-api]
    Api --> Db[(SQL Server)]
    Api --> S3[(AWS S3<br/>images)]
```

The browser never reaches the API. The API has no public address; it sits only on the same internal Docker network as the WebUI.

---

## Tech stack

| Area | Technology |
|---|---|
| Platform | .NET 9, ASP.NET Core (Web API + MVC/Razor) |
| Data | Entity Framework Core 9, SQL Server |
| Identity | ASP.NET Core Identity, JWT Bearer, cookie authentication |
| Validation / Mapping | FluentValidation, Mapster |
| DI | Scrutor (automatic registration by assembly scanning) |
| File storage | AWS S3 |
| API documentation | OpenAPI + Scalar |
| Admin UI | Tabler (Bootstrap-based), tom-select, HugeRTE, list.js |
| Public site UI | My own HTML/SCSS template (Bootstrap) |
| Container / CI-CD | Docker (multi-stage, non-root), GitHub Actions, GHCR |
| Server | Ubuntu VPS, Caddy, SQL Server 2022 (Docker) |

---

## Best practices applied

A short summary for each item; details are in [Deep dive](#deep-dive).

| Topic | Source | What was done |
|---|---|---|
| **Layered architecture / dependency direction** | Course | `API → Business → DataAccess → Entity`; WebUI is a separate client |
| **Result Pattern** | Course | Services don't throw for expected failures, they return `BaseResult<T>`; the error type (`ErrorType`) maps to the HTTP status code |
| **Repository + Unit of Work** | Course | The generic repository doesn't save; saving happens in one place (`IUnitOfWork`) |
| **Soft delete + audit** | Course | A `SaveChangesInterceptor` turns deletes into `IsDeleted = true`, `CreatedAt/UpdatedAt` are automatic; a global query filter hides deleted rows |
| **DTO separation / over-posting protection** | Course | Separate Create/Update/Result DTOs; only Result derives from `BaseDto` |
| **Validation** | Course | FluentValidation for every entity; error messages in Turkish |
| **DRY** | Course | Automatic DI scanning; generic `CrudService` and `CrudController` skeleton on the admin side |
| **Secure-by-default authorization** | Course + Extra | Global `AuthorizeFilter`; every endpoint is closed by default, open ones are marked `[AllowAnonymous]` |
| **Permission-based access** | Extra | Permission derived from controller name + HTTP method, anything undefined is denied |
| **Identity security** | Course + Extra | Account lockout, same error message to prevent user enumeration, `ClockSkew = 0`, separate Admin/Site cookie schemes |
| **Secret management** | Course | User Secrets in development, environment variables in production; no secrets in the repo |
| **Resilience** | Extra | Timeouts, fail-fast, per-section fallback views |
| **Performance** | Extra | Server-side pagination and counts, caching for layout data |
| **SEO** | Extra | Meta/OG tags, canonical, sitemap, robots, `noindex` for the panel |
| **Container and CI/CD** | Extra | Multi-stage, non-root images; automatic deployment with a restricted SSH key |
| **Backups** | Extra | Automatic nightly database backup, kept for 7 days |

---

## Deep dive

<details>
<summary><b>Result Pattern and error handling</b></summary>

Services don't throw exceptions for expected failures (record not found, validation error, conflict):

```csharp
BaseResult<T>.Success(data)
BaseResult.Success()
BaseResult<T>.Fail("Message", ErrorType.NotFound)
BaseResult<T>.Fail(validationResult.Errors)   // FluentValidation errors
```

Every failure carries an `ErrorType` (`NotFound`, `Validation`, `Conflict`, `Unauthorized`). A single helper in the API (`ToActionResult`) maps it to `404 / 400 / 409 / 401`, so controllers stay one-liners:

```csharp
[HttpGet("{id:guid}")]
public async Task<ActionResult<BaseResult<ResultNewsDto>>> GetById(Guid id)
    => ToActionResult(await newsService.GetByIdAsync(id));
```

**Why?** Exceptions are expensive and hard to read for expected flows; a result object turns failure into typed data.
**Trade-off:** Every service method's return type has to be wrapped.
</details>

<details>
<summary><b>Data access: Repository, Unit of Work, soft delete</b></summary>

- `IGenericRepository<T>` only **tracks** changes, it doesn't save. Saving goes through `IUnitOfWork.SaveChangesAsync()` in one place; changes across several repositories are saved in a single transaction.
- `AuditDbContextInterceptor` stamps dates on `Added/Modified` entries and turns the `Deleted` state into a **soft delete**. So `Delete()` never physically removes a row.
- `AppDbContext` applies a **global `!IsDeleted` filter** to every `BaseEntity` type through reflection and expression trees. Adding a new entity needs nothing extra.
- Related records (e.g. a news item's comments, a team member's social links) are soft-deleted before the parent.

**Trade-off:** With soft delete tables grow and uniqueness constraints need care.
</details>

<details>
<summary><b>Automatic DI registration (Scrutor)</b></summary>

Each layer exposes its own `Add<...>Ext` extension method. Scrutor scans the assembly through an empty `...Assembly` marker class:

- DataAccess: classes whose name ends with `Repository`, `IUnitOfWork`, and the open generic `IGenericRepository<>`
- Business: classes whose name ends with `Service` and all FluentValidation validators

A new service/validator needs **no manual registration**; following the naming convention is enough. Everything is `Scoped` (they depend on the DbContext, so they must not be Singleton).
</details>

<details>
<summary><b>DTO design and validation</b></summary>

- `Create…Dto`, `Update…Dto` and `Result…Dto` are separate per entity. Only the Result DTO carries `Id/CreatedAt/UpdatedAt`; Create/Update having no `Id`/`IsDeleted`-style fields prevents **over-posting** attacks.
- FluentValidation validators run on the entity; shared rules (such as URL validation) live in `RuleBuilderExtensions`.
- Mapping uses Mapster; related fields (category name, tag list, etc.) are configured with `IRegister` classes.
- For many-to-many relations (news–tag, project–service) the service checks that all ids exist, then clears the collection and re-adds.
- Records such as categories/tags are **protected from deletion while in use** (`Conflict`).
</details>

<details>
<summary><b>Authentication and authorization</b> (Course + Extra: permission matrix, separate cookie schemes)</summary>

*Course scope: Identity, JWT, role management, panel login. Extra: permission system, separate cookie schemes, account lockout, visitor accounts.*

**API side**
- Users/roles are managed with ASP.NET Core Identity; a successful login produces an HMAC-SHA256 signed **JWT** (with role and permission claims).
- **Secure by default:** a global `AuthorizeFilter` closes every endpoint; public ones are explicitly marked `[AllowAnonymous]`. `BaseApiController` also carries the authorization attribute, so a forgotten endpoint doesn't stay open.
- Account lockout: 5 wrong passwords → locked for 15 minutes. Unknown email and wrong password return the **same message** (to prevent user enumeration).
- Password/Identity error texts are in Turkish via `TurkishIdentityErrorDescriber`.

**Permission system (role-based, editable from the panel)**
- Permission names look like `Module.Action` (`News.Edit`, `Users.View` …). The single source is `PermissionCatalog`.
- Permissions are stored as Identity **role claims** (no extra table). The permissions of a user's roles are merged into a single `permissions` claim in the JWT.
- A global `PermissionAuthorizationFilter` derives the required permission from the **controller name + HTTP method** (GET/POST/PUT/DELETE → View/Create/Edit/Delete). Anything that doesn't match is **denied**, so a new controller stays closed until it is defined in the catalog.
- The `Admin` role passes every check; permissions for other roles are edited in the **permission matrix** of the admin panel.
- The `[AuthenticatedOnly]` attribute is for actions that need a login but no panel permission (e.g. a visitor posting a comment).

**WebUI side**
- **Two separate cookie schemes** (`AdminCookie`, `SiteCookie`) for admin and public site, plus a *policy scheme* that picks one by path. A visitor's cookie is never recognized under `/Admin`.
- Panel login rejects accounts without panel access.
- The JWT is stored in the cookie and added to every API request by a `DelegatingHandler`; on a 401 the session is signed out and redirected to the relevant login.
- In views, `User.Can("News.Edit")` hides menu items and buttons according to permissions.

**Trade-off:** Permission changes are carried in the JWT, so they take effect only after the user logs in again.
</details>

<details>
<summary><b>Admin CRUD skeleton (DRY)</b></summary>

The repeated code of the 14 admin entities is collected in two generic classes:

- `CrudService<TResult, TCreate, TUpdate>`: GetAll / GetById / Create / Update / Delete and **conditional image upload** (if no file is chosen the existing image is kept). An entity-specific service only supplies the endpoint name.
- `CrudController<TResult, TCreate, TUpdate>`: Index / Create / Edit / Delete actions with `virtual` hooks for customization (`AllowCreate`, `AllowEdit`, `LoadLookupsAsync` …).

Delete is a POST done through a confirmation modal; success/error messages are shown via `TempData`. Validation errors from the API are written back onto the form by an `ExceptionFilter`.
</details>

<details>
<summary><b>Public site and the ViewComponent approach</b> (Course: ViewComponent approach · Extra: site, caching, filtering)</summary>

- Pages are split into components with **ViewComponents** (banner, about, services, projects, testimonials, news, navbar, footer ...). Each component loads its own data; with no data the section hides itself.
- Navbar and footer data (contact info, project categories) is loaded through a single `SiteInfoProvider` and **cached for 5 minutes**.
- Page URLs are SEO-friendly Turkish slugs (`/hakkimizda`, `/projeler`, `/haber/{id}` …).
- Form submissions follow the **PRG (Post/Redirect/Get)** pattern.
- Admin HTML (news/project descriptions) is rendered with `Html.Raw`, only because it comes from a trusted source.
</details>

<details>
<summary id="resilience-the-site-survives-an-api-outage"><b>Resilience: the site survives an API outage</b> (Extra)</summary>

- Typed `HttpClient`s have timeouts (longer for uploads).
- `ApiUnavailableException` is thrown for an unreadable body and for HTTP 5xx.
- `SafeViewComponent` is the base of all home-page/page components: it catches connection/timeout/JSON errors, logs them and renders the view with an empty model; the section hides itself.
- A per-request `ApiHealth` makes the other components **fail fast** after the first failed call (no repeated timeouts for each one).
- Whole-page fallback: `PublicApiFailureFilter` shows a plain error page with `503`.
</details>

<details>
<summary><b>Container, CI/CD and operations</b> (Extra)</summary>

- **Images:** multi-stage Dockerfiles for API and WebUI, non-root user, `TZ=Europe/Istanbul`. Pushed to GHCR with `latest` (only from `main`) and `sha-<7>` tags.
- **GitHub Actions:** push to `main` → images are built and published → SSH to the server and run only `deploy.sh`. The SSH key is restricted with a **forced command** on the server, so GitHub can run nothing else. The server host key is pinned.
- **Network:** Only the reverse proxy opens a port. The API has no public address.
- **Reverse proxy compatibility:** `UseForwardedHeaders` comes first; `X-Forwarded-Host` is deliberately **not trusted**, which together with `AllowedHosts` protects against Host header spoofing. WebUI Data Protection keys are kept on a persistent volume (otherwise sessions die on every restart).
- **Database:** The app connects with a separate SQL login that only has `datareader/datawriter` (no `sa`). Migrations are deliberately run **manually**, not automatically on app start.
- **Backups:** Automatic `.bak` every night, kept for 7 days.
- **Rollback:** Go back to a previous version by setting `IMAGE_TAG=sha-<7>` in the server's `.env`.
- **Secrets:** User Secrets in development; in production only the server's `.env` (never committed). Secrets reach only the API container.
</details>

<details>
<summary><b>SEO</b> (Extra)</summary>

The `<head>` is fed from each page's content through `ViewData`: title, description (HTML stripped and cut at a word boundary to ~160 characters), canonical (without the query string), Open Graph and Twitter tags. `/sitemap.xml` lists static pages, active services, projects and published news. Admin and account paths are kept out of indexing with `robots.txt` and `X-Robots-Tag: noindex`.
</details>

---

## Running locally

### Requirements

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- SQL Server (LocalDB, Express or Docker)
- (Optional) an AWS S3 bucket for image upload

### 1. Clone the repo

```bash
git clone https://github.com/fatihaltuntas0/ArchiArk-Architecture.git
cd ArchiArk-Architecture
```

### 2. Set the secrets (User Secrets)

Secrets are not kept in the repo. For the API project:

```bash
cd ArchiArk.API
dotnet user-secrets set "ConnectionStrings:SqlConnection" "Server=localhost;Database=ArchiArk;Trusted_Connection=True;TrustServerCertificate=True"
dotnet user-secrets set "JwtTokenOptions:Issuer" "ArchiArk"
dotnet user-secrets set "JwtTokenOptions:Audience" "ArchiArk"
dotnet user-secrets set "JwtTokenOptions:Key" "<a random key of at least 32 characters>"
dotnet user-secrets set "JwtTokenOptions:ExpireInMinutes" "60"

# First admin account (created once at app startup)
dotnet user-secrets set "SeedAdmin:FirstName" "Admin"
dotnet user-secrets set "SeedAdmin:LastName" "User"
dotnet user-secrets set "SeedAdmin:UserName" "admin"
dotnet user-secrets set "SeedAdmin:Email" "admin@example.com"
dotnet user-secrets set "SeedAdmin:Password" "<a strong password, at least 8 characters>"

# Only if you want to try image upload
dotnet user-secrets set "AWS:AccessKey" "..."
dotnet user-secrets set "AWS:SecretKey" "..."
dotnet user-secrets set "AWS:BucketName" "..."
```

The WebUI's API address is set by `ApiOptions:BaseUrl` in `ArchiArk.WebUI/appsettings.json` and **must end with `/api/`** (e.g. `http://localhost:5063/api/`). The local API port is defined in `launchSettings.json`.

### 3. Create the database

```bash
dotnet ef database update --project ArchiArk.DataAccess --startup-project ArchiArk.API
```

### 4. Run

API first, then WebUI (in two separate terminals):

```bash
dotnet run --project ArchiArk.API
dotnet run --project ArchiArk.WebUI
```

| Address | What |
|---|---|
| `http://localhost:5212` | Public site |
| `http://localhost:5212/Admin` | Admin panel (sign in with the admin you seeded) |
| `http://localhost:5063/scalar/v1` | API documentation (Scalar, Development only) |

> To add a new migration:
> `dotnet ef migrations add <Name> --project ArchiArk.DataAccess --startup-project ArchiArk.API`

---

## Deployment (CI/CD)

Every push to the `main` branch triggers this flow:

```mermaid
flowchart LR
    Push[git push main] --> Build[GitHub Actions<br/>build API + WebUI images]
    Build --> GHCR[(GHCR)]
    Build --> Deploy[SSH: restricted key<br/>deploy.sh only]
    Deploy --> Pull[docker compose pull + up -d]
```

Server configuration files (compose, backup scripts, runbook) are deliberately not kept in this repo.

---

## Known gaps

- No test project yet (unit/integration tests are planned).
- No spam protection for comments yet (rate limit, email verification, moderation).
- File type/size validation for uploaded images is yet to be added.
- `News.AuthorName` is a temporary field; an `AppUser` relation will be added for the author.
- Permission changes don't take effect until the user logs in again (they are carried in the JWT).

---

## Acknowledgements

Thanks to [Erhan Gündüz](https://www.udemy.com/course/net-9-api-mvc-n-layered-best-practices-mimari-gelistirme/) for the course that gave the architectural foundation.

---

## Author

**Fatih Altuntaş** · [GitHub](https://github.com/fatihaltuntas0)
