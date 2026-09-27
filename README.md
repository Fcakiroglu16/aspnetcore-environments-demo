# ASP.NET Core Environments Demo

Small Web API showing how ASP.NET Core resolves configuration per environment, including a custom environment name.

## What It Demonstrates

- `appsettings.json` as the base, overridden by `appsettings.{Environment}.json`
- Four environments: `Development`, `Staging`, `Alfa` (custom) and `Production`
- Switching environments via `ASPNETCORE_ENVIRONMENT`
- Environment-conditional pipeline configuration in `Program.cs`
- OpenAPI plus a Scalar API reference UI in development

## Getting Started

```bash
git clone https://github.com/Fcakiroglu16/aspnetcore-environments-demo.git
cd aspnetcore-environments-demo/OguzhanHocaEgitim

ASPNETCORE_ENVIRONMENT=Alfa dotnet run
```

On Windows PowerShell:

```powershell
$env:ASPNETCORE_ENVIRONMENT="Alfa"; dotnet run
```

In development the Scalar UI is served at `/scalar/v1`.

## Requirements

- .NET SDK
