# AppointmentAPI

Lightweight ASP.NET Core Web API for managing appointments. This README explains how to run the project, the API surface (register/login), authentication, required configuration, and the core technologies used.

## Overview
AppointmentAPI exposes endpoints to register users and authenticate via JWT. Authenticated requests should present a Bearer token returned by the `login` endpoint.

## Technologies
- C# 12
- .NET 8 (ASP.NET Core Web API)
- Entity Framework Core (DbContext: `AppDbContext`)
- JWT authentication (token generation in `AuthService`)
- Dependency Injection via built-in ASP.NET Core DI
- Uses a relational database through EF Core (e.g., SQL Server, PostgreSQL)

## Prerequisites
- .NET 8 SDK installed
- (Optional) SQL Server / PostgreSQL instance or other EF Core-supported DB
- Visual Studio 2022 or VS Code
- dotnet-ef tool for migrations (optional)

Install EF CLI (if needed):

## Configuration
Create an `appsettings.Development.json` or set environment variables. Typical keys used by this project:

- `ConnectionStrings:DefaultConnection` — EF Core database connection string.
- `Jwt:Key` / `Issuer` / `Audience` — used by `AuthService.GenerateToken` to build JWTs.

Make sure secrets (JWT key, DB password) are stored securely (user secrets, environment variables, or a secrets store) in production.

## Run locally
1. Clone repo
2. Update `appsettings` with your DB and JWT values
3. Apply EF Core migrations (if migrations are present)
4. Run:

The API defaults to `http://localhost:5000` / `https://localhost:5001` depending on launch settings.

## API Endpoints

- POST `/api/auth/register`  
  Request body: `RegisterDTO`
  Responses:
- 200 OK — created user (or success payload from service)
- 400 Bad Request — missing fields
- 409 Conflict — email already in use

- POST `/api/auth/login`  
  Request body: `LoginDTO`
  Responses:
- 200 OK — returns `{ "token": "<jwt>" }` inside `ApiResponse`
- 400 Bad Request — missing fields
- 401 Unauthorized — invalid credentials

## Example curl (login)
The API expects standard JWT authentication; roles (if included) are available as claims. Ensure the token generator adds a role claim (e.g., claim type `ClaimTypes.Role` or `"role"` depending on verification code).

## Database / EF Core
- Add migrations
