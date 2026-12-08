# SocialSphere

### A layered social networking API built with ASP.NET Core and SQLite

SocialSphere is a .NET solution for community-oriented social features. Its API
currently focuses on event management, event invitations, and notifications,
backed by an automatically initialized SQLite database.

## Features

- Create, list, retrieve, update, and delete community events.
- Invite users to events and manage invitation status.
- Create, retrieve, list, and mark notifications as read.
- Explore the API through the integrated Swagger UI.
- Start locally with SQLite; the database and a demo user are initialized on
  first run.

## Technology

- C# and .NET 8
- ASP.NET Core Web API and MVC
- Entity Framework Core 8
- SQLite
- Swagger / OpenAPI

## Solution structure

| Project | Responsibility |
| --- | --- |
| `SocialMediaApp.API` | REST API, Swagger, and application startup |
| `SocialMediaApp.Dominio` | Domain entities, DTOs, and repository contracts |
| `SocialMediaApp.Persistencia` | Entity Framework Core context and repositories |
| `SocialMediaApp.Presentacion` | MVC presentation project |

The solution follows a layered structure that separates API concerns, domain
types, and data access.

## Getting started

### Requirements

- .NET 8 SDK

### Run the API

From the repository root, restore dependencies and build the solution:

```powershell
dotnet restore .\SocialMediaApp.sln
dotnet build .\SocialMediaApp.sln
```

Start the API:

```powershell
dotnet run --project .\SocialMediaApp.API\SocialMediaApp.API.csproj
```

If `Microsoft.AspNetCore.App` 8 is not installed but a newer ASP.NET Core
runtime is available, PowerShell can roll the application forward:

```powershell
$env:DOTNET_ROLL_FORWARD = "Major"
dotnet run --project .\SocialMediaApp.API\SocialMediaApp.API.csproj
```

Open Swagger at <http://localhost:5142/swagger>.

On first startup, the API creates
[`SocialMediaDB.db`](SocialMediaApp.API/SocialMediaDB.db) in the API project
directory and seeds a demo user if the username and email are not already
present. Existing user data is not overwritten.

### Demo account

| Field | Value |
| --- | --- |
| Username | `demo` |
| Email | `demo@socialmedia.local` |
| Password | `Demo123!` |
| User ID (fresh database) | `1` |

The current API does not include a login or authentication endpoint. Use the
demo user's ID when testing endpoints that accept a `UsuarioId`. The seeded
credentials are for local demonstration only; authentication and secure
password hashing must be implemented before production use.

## API examples

The following routes are available in the current API:

| Area | Method | Route |
| --- | --- | --- |
| Events | `GET` | `/api/EventoControllerAPI/obtenerTodosLosEventos` |
| Events | `POST` | `/api/EventoControllerAPI/crear` |
| Events | `GET` | `/api/EventoControllerAPI/ObtenerEventosPorID?eventoId={id}` |
| Invitations | `GET` | `/api/InvitarEventoControllerAPI/ListarInvitadoEvento` |
| Invitations | `POST` | `/api/InvitarEventoControllerAPI/InvitarUsuario` |
| Notifications | `GET` | `/api/NotificacionesControllerAPI/ObtenerNotificaciones` |
| Notifications | `POST` | `/api/NotificacionesControllerAPI/CrearNotificacion` |
| Notifications | `PUT` | `/api/NotificacionesControllerAPI/{id}/marcar-leida` |

See Swagger for request schemas and the complete endpoint list.

## Development status

This is an actively evolving project. The current implementation provides
event, invitation, and notification API workflows; authentication and several
other social-network features are not implemented yet.
