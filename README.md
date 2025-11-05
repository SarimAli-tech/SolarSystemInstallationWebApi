# SolarSystemInstallation

Minimal .NET 8 Web API solution skeleton (ADO.NET + JWT + Role-based authorization)
Projects:
- SolarSystemInstallation.API (Web API)
- SolarSystemInstallation.Application (Services)
- SolarSystemInstallation.Infrastructure (ADO.NET helpers, repositories)
- SolarSystemInstallation.Domain (Models)

## Quick start (CLI)
1. Install .NET 8 SDK.
2. From this folder run:
   dotnet new sln -n SolarSystemInstallation
   dotnet sln add SolarSystemInstallation.API/SolarSystemInstallation.API.csproj
   dotnet sln add SolarSystemInstallation.Application/SolarSystemInstallation.Application.csproj
   dotnet sln add SolarSystemInstallation.Infrastructure/SolarSystemInstallation.Infrastructure.csproj
   dotnet sln add SolarSystemInstallation.Domain/SolarSystemInstallation.Domain.csproj
3. Update `appsettings.json` in API project with your DB connection string and JWT secrets.
4. Open solution in Visual Studio or run:
   dotnet build
   dotnet run --project SolarSystemInstallation.API

## Postman / Debug
- POST /api/auth/login -> body { "username": "...", "password":"..." }
- Use returned Bearer token for Authorization header to call protected endpoints.
