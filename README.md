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

## Repository
https://github.com/Aiza584/Lab10_Products_REST_API

## Lab Manual
The full lab manual for Labs 6–10, with the code walkthrough, screenshots and UML diagrams, is in [docs/Labs_6_to_10_Lab_Manual.docx](docs/Labs_6_to_10_Lab_Manual.docx).

| Lab | Repository |
|---|---|
| Lab 6 | https://github.com/Aiza584/Lab6_GridView_WebForms |
| Lab 7 | https://github.com/Aiza584/Lab7_Books_RazorPages |
| Lab 8 | https://github.com/Aiza584/Lab8_Products_Razor_Repository |
| Lab 9 | https://github.com/Aiza584/Lab9_Products_MVC |
| Lab 10 | https://github.com/Aiza584/Lab10_Products_REST_API |

## UML Diagrams

### Use Case Diagram
![Use Case Diagram](docs/diagrams/lab10_usecase.png)

### Class Diagram
![Class Diagram](docs/diagrams/lab10_class.png)

### Sequence Diagram
![Sequence Diagram](docs/diagrams/lab10_sequence.png)
