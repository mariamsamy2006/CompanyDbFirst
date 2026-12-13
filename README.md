# Company Management API (Database First)

ASP.NET Core 8 Web API, EF Core **Database First**, SQL Server, JWT and role-based authorization.

## Quick start (Windows)
Extract, then double-click `START.bat`. It creates `CompanyDB` from `database/CompanyDB.sql`, stores a random JWT key in user-secrets, scaffolds the models (first run), and opens Swagger.

## Manual setup
1. Run `database/CompanyDB.sql` in SSMS.
2. Set the connection string in `CompanyApi/appsettings.json` (`ConnectionStrings:DefaultConnection`).
3. Set the JWT key (32+ characters): `dotnet user-secrets set "Jwt:Key" "<random>" --project CompanyApi`
4. `dotnet run --project CompanyApi --launch-profile http` then open http://localhost:5080/swagger

## Database First scaffolding
Package Manager Console:
```
Scaffold-DbContext "Server=.;Database=CompanyDB;Trusted_Connection=True;TrustServerCertificate=True;" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models -Context CompanyContext -NoOnConfiguring -Force
```
CLI equivalent:
```
dotnet ef dbcontext scaffold "<connection string>" Microsoft.EntityFrameworkCore.SqlServer --project CompanyApi --output-dir Models --context CompanyContext --no-onconfiguring --force
```
No Code First migrations are used; the database is the source of truth.

## Test users (sample data only)
| Username | Password | Role |
|---|---|---|
| admin | Admin@123 | Admin |
| user | User@123 | User |

## Get a JWT
`POST /api/auth/login` with `{"username":"admin","password":"Admin@123"}`. Copy `token`, then click **Authorize** in Swagger (or send `Authorization: Bearer <token>`).

## Access
Admin: full CRUD. User: read only. No token: login only (401 elsewhere).

## Postman
Import both files in `postman/`, select the environment, run the whole collection in order.

## Design notes
DTOs for all requests and responses; password hashes are never returned. Deleting a department with employees returns 409. Duplicate employee email returns 409.
