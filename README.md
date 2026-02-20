# Company API (ASP.NET Core Web API)

A sample ASP.NET Core Web API implementing a layered architecture (Presentation, Service, Repository, Entities, Contracts, Shared). The project demonstrates building a production-ready REST API with features such as paging, filtering, validation, DTO mapping, authentication (JWT), rate limiting and more.

Key features
- Clean layered architecture: Controllers → Services → Repositories → Entities
- DTOs and AutoMapper for mapping between entities and transfer objects
- Data shaping and pagination
- Validation filters and centralized error handling
- JWT authentication and role-based identity
- Rate limiting (IP-based)
- Swagger/OpenAPI documentation

Technologies
- .NET 8
- ASP.NET Core Web API
- Entity Framework Core (SQL Server)
- AutoMapper
- Swashbuckle (Swagger)
- NLog
- AspNetCoreRateLimit

Getting started

Prerequisites
- .NET 8 SDK
- SQL Server or SQL Server Express

Build and run
1. Restore packages:
   `dotnet restore`
2. Update the connection string in `appsettings.json` (or use the `DefaultConnection` environment variable).
3. Run the project (from the solution root):
   `dotnet run --project Company/Company.csproj`
4. Open Swagger UI: `https://localhost:<port>/swagger`

Project structure (high level)
- `Presentation` – Web API controllers and model binders
- `Service` – Business logic and data shaping
- `Repository` – EF Core DbContext and repository implementations
- `Contracts` – Interfaces for repositories, services and utilities
- `Entities` – Domain models and DTOs
- `Shared` – Shared DTOs, request features and helpers
- `Company` – Host project with DI and middleware registrations

Testing
- Add and run unit/integration tests against the Service and Repository layers. Use in-memory providers or a test database for EF Core.

Acknowledgements
- Project implementation was guided by concepts from the "Ultimate ASP.NET Core Web API" book (used as reference/inspiration). No copyrighted content is reproduced here.

License
- This repository is provided as-is. Add a license file if you want to publish.  
