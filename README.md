# Lab 10 — ASP.NET Core REST API with EF Core, MSSQL, File Upload & Swagger

Implemented per the Lab 10 tutorials (`https://www.youtube.com/watch?v=_Or6UoNxG_Q` and `https://www.youtube.com/watch?v=E-1ddOLyz0Y`).

## Features
- ASP.NET Core 8 Web API (`PMS_API`) with `AppDbContext` (Entity Framework Core 8 + SQL Server)
- `ProductsController` (`api/Products`) supporting `GET`, `GET {id}`, `POST` (`[FromForm]` + `IFormFile photo`), `PUT {id}`, and `DELETE {id}`
- Image upload validation (`.jpg`, `.jpeg`, `.png`, `.webp`, `<= 5 MB`) stored in `wwwroot/uploads/` and served via `UseStaticFiles()`
- Swagger / OpenAPI UI at `/swagger/index.html` via `Swashbuckle.AspNetCore` v6.6.2

## Database Setup
Run `setup_db.sql` against `(LocalDB)\MSSQLLocalDB` to create `Lab10DB` and `dbo.products`.

## Running
```powershell
dotnet restore
dotnet run
```
Then open `/swagger` in your browser.
