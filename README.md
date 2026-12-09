# EF Core Migrations Demo

Demonstrates **Entity Framework Core code-first migrations** on SQL Server with a Blog → Post → Comment model.

## What it shows
- Fluent API configuration: table names, required fields, max lengths, default values
- One-to-many relations with cascade delete and indexes
- Creating and applying migrations, generating SQL scripts and **migration bundles** (`efbundle`)
- Connection string from `appsettings.json` or an environment variable

## Run
```bash
dotnet ef database update
dotnet run
```

## Tech
C#, ASP.NET Core, Entity Framework Core, SQL Server, Swagger
